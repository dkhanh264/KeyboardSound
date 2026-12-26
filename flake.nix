{
  description = "KeyboardSound - Low-latency mechanical keyboard & mouse sound daemon for Linux/Wayland";

  inputs = {
    nixpkgs.url = "github:NixOS/nixpkgs/nixos-26.05";
  };

  outputs = { self, nixpkgs }:
    let
      systems = [ "x86_64-linux" "aarch64-linux" ];
      forAllSystems = nixpkgs.lib.genAttrs systems;

      mkPackage = pkgs: enableTray:
        pkgs.stdenv.mkDerivation {
          pname = if enableTray then "keyboardsound" else "keyboardsound-headless";
          version = "1.2.0";

          src = pkgs.lib.cleanSourceWith {
            src = ./.;
            filter = path: _type:
              let rel = pkgs.lib.removePrefix (toString ./. + "/") (toString path);
              in rel == "linux"
                 || pkgs.lib.hasPrefix "linux/" rel
                 || rel == "sounds"
                 || rel == "sounds/profiles"
                 || pkgs.lib.hasPrefix "sounds/profiles/" rel
                 || rel == "sounds/mouse"
                 || pkgs.lib.hasPrefix "sounds/mouse/" rel;
          };

          nativeBuildInputs = [
            pkgs.pkg-config
            pkgs.makeWrapper
          ];

          buildInputs =
            [ pkgs.libpulseaudio ]
            ++ pkgs.lib.optionals enableTray [ pkgs.systemdLibs ];

          buildPhase = ''
            runHook preBuild
            make -C linux \
              ENABLE_TRAY=${if enableTray then "1" else "0"} \
              PREFIX="$out" \
              PROFILES_DIR="$out/share/keyboardsound/sounds/profiles" \
              MOUSE_DIR="$out/share/keyboardsound/sounds/mouse" \
              ICONS_DIR="$out/share/keyboardsound/icons" \
              SYSTEMD_USER_DIR="$out/lib/systemd/user" \
              DESKTOP_DIR="$out/share/applications"
            runHook postBuild
          '';

          installPhase = ''
            runHook preInstall
            make -C linux install \
              ENABLE_TRAY=${if enableTray then "1" else "0"} \
              PREFIX="$out" \
              PROFILES_DIR="$out/share/keyboardsound/sounds/profiles" \
              MOUSE_DIR="$out/share/keyboardsound/sounds/mouse" \
              ICONS_DIR="$out/share/keyboardsound/icons" \
              SYSTEMD_USER_DIR="$out/lib/systemd/user" \
              DESKTOP_DIR="$out/share/applications"
            wrapProgram "$out/bin/keyboardsound" \
              --set-default KEYBOARDSOUND_PROFILES_DIR "$out/share/keyboardsound/sounds/profiles" \
              --set-default KEYBOARDSOUND_MOUSE_DIR "$out/share/keyboardsound/sounds/mouse" \
              --set-default KEYBOARDSOUND_ICONS_DIR "$out/share/keyboardsound/icons" \
              --prefix PATH : "${pkgs.lib.makeBinPath [ pkgs.libnotify pkgs.xdg-utils ]}"
            runHook postInstall
          '';

          doInstallCheck = true;
          installCheckPhase = ''
            runHook preInstallCheck
            "$out/bin/keyboardsound" --help >/dev/null
            "$out/bin/keyboardsound" self-test --offline
            runHook postInstallCheck
          '';

          meta = {
            description =
              if enableTray then
                "Low-latency mechanical keyboard and mouse sound daemon for Linux/Wayland"
              else
                "Low-latency mechanical keyboard and mouse sound daemon for Linux/Wayland (headless, no libsystemd)";
            license = pkgs.lib.licenses.mit;
            mainProgram = "keyboardsound";
            platforms = systems;
          };
        };
    in
    {
      packages = forAllSystems (system:
        let pkgs = import nixpkgs { inherit system; };
        in {
          default = mkPackage pkgs true;
          headless = mkPackage pkgs false;
        });

      apps = forAllSystems (system: {
        default = {
          type = "app";
          program = "${self.packages.${system}.default}/bin/keyboardsound";
        };
      });

      devShells = forAllSystems (system:
        let pkgs = import nixpkgs { inherit system; };
        in {
          default = pkgs.mkShell {
            nativeBuildInputs = [ pkgs.pkg-config pkgs.gnumake ];
            buildInputs = [ pkgs.libpulseaudio pkgs.systemdLibs ];
          };
        });
    };
}
