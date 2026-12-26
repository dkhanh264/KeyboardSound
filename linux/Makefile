CXX ?= g++
PKG_CONFIG ?= pkg-config
ENABLE_TRAY ?= 1

PREFIX ?= /usr/local
PROFILES_DIR ?= $(PREFIX)/share/keyboardsound/sounds/profiles
MOUSE_DIR ?= $(PREFIX)/share/keyboardsound/sounds/mouse
ICONS_DIR ?= $(PREFIX)/share/keyboardsound/icons
SYSTEMD_USER_DIR ?= $(PREFIX)/lib/systemd/user
DESKTOP_DIR ?= $(PREFIX)/share/applications

PULSE_CFLAGS := $(shell $(PKG_CONFIG) --cflags libpulse)
PULSE_LIBS := $(shell $(PKG_CONFIG) --libs libpulse)
ifeq ($(ENABLE_TRAY),1)
SYSTEMD_CFLAGS := $(shell $(PKG_CONFIG) --cflags libsystemd)
SYSTEMD_LIBS := $(shell $(PKG_CONFIG) --libs libsystemd)
TRAY_CPPFLAGS := -DKEYBOARDSOUND_ENABLE_TRAY=1
else
SYSTEMD_CFLAGS :=
SYSTEMD_LIBS :=
TRAY_CPPFLAGS := -DKEYBOARDSOUND_ENABLE_TRAY=0
endif

CXXFLAGS ?= -O2
CXXFLAGS += -std=c++20 -Wall -Wextra -Wpedantic -pthread $(PULSE_CFLAGS) $(SYSTEMD_CFLAGS) $(TRAY_CPPFLAGS) \
            -DKEYBOARDSOUND_DEFAULT_PROFILES_DIR=\"$(PROFILES_DIR)\" \
            -DKEYBOARDSOUND_DEFAULT_MOUSE_DIR=\"$(MOUSE_DIR)\" \
            -DKEYBOARDSOUND_DEFAULT_ICONS_DIR=\"$(ICONS_DIR)\"
LDFLAGS += -pthread $(PULSE_LIBS) $(SYSTEMD_LIBS) -lm

SRCS := \
	src/wav_audio.cpp \
	src/audio_engine.cpp \
	src/input_monitor.cpp \
	src/config.cpp \
	src/ipc.cpp \
	src/tray_sni.cpp \
	src/main.cpp

OBJS := $(SRCS:.cpp=.o)
TARGET := keyboardsound

.PHONY: all clean install uninstall

all: $(TARGET)

$(TARGET): $(OBJS)
	$(CXX) $(CXXFLAGS) -o $@ $^ $(LDFLAGS)

src/%.o: src/%.cpp
	$(CXX) $(CXXFLAGS) -c -o $@ $<

install: $(TARGET)
	install -Dm755 $(TARGET) "$(DESTDIR)$(PREFIX)/bin/$(TARGET)"
	install -d "$(DESTDIR)$(PROFILES_DIR)" "$(DESTDIR)$(MOUSE_DIR)" "$(DESTDIR)$(ICONS_DIR)"
	cp -r ../sounds/profiles/. "$(DESTDIR)$(PROFILES_DIR)/"
	cp -r ../sounds/mouse/. "$(DESTDIR)$(MOUSE_DIR)/"
	install -m644 icons/*.svg "$(DESTDIR)$(ICONS_DIR)/"
	install -d "$(DESTDIR)$(SYSTEMD_USER_DIR)" "$(DESTDIR)$(DESKTOP_DIR)"
	sed 's|@BINDIR@|$(PREFIX)/bin|g' systemd/keyboardsound.service.in > "$(DESTDIR)$(SYSTEMD_USER_DIR)/keyboardsound.service"
	chmod 644 "$(DESTDIR)$(SYSTEMD_USER_DIR)/keyboardsound.service"
	sed 's|@BINDIR@|$(PREFIX)/bin|g' keyboardsound.desktop.in > "$(DESTDIR)$(DESKTOP_DIR)/keyboardsound.desktop"
	chmod 644 "$(DESTDIR)$(DESKTOP_DIR)/keyboardsound.desktop"

uninstall:
	rm -f "$(DESTDIR)$(PREFIX)/bin/$(TARGET)"
	rm -rf "$(DESTDIR)$(PREFIX)/share/keyboardsound"
	rm -f "$(DESTDIR)$(SYSTEMD_USER_DIR)/keyboardsound.service"
	rm -f "$(DESTDIR)$(DESKTOP_DIR)/keyboardsound.desktop"

clean:
	rm -f $(OBJS) $(TARGET)
