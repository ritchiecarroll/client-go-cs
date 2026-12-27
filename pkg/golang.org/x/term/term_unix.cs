// Copyright 2019 The Go Authors. All rights reserved.
// Use of this source code is governed by a BSD-style
// license that can be found in the LICENSE file.

namespace go.golang.org.x;

using unix = go.golang.org.x.sys.unix_package;
using go.golang.org.x.sys;
using io = io_package;

partial class term_package {

partial struct state {
    internal unix.Termios termios;
}

internal static bool isTerminal(nint fd) {
    var (_, err) = unix.IoctlGetTermios(fd, ioctlReadTermios);
    return err == nil;
}

internal static (ж<State>, error) makeRaw(nint fd) {
    var (termios, err) = unix.IoctlGetTermios(fd, ioctlReadTermios);
    if (err != nil) {
        return (default, err);
    }

    ref var oldState = ref heap<State>(new State(new state(termios: termios.Value)), out var ᏑoldState);

    termios.Iflag &= unchecked((uint32)~(uint32)((uint32)((UntypedInt)((UntypedInt)((UntypedInt)((UntypedInt)((UntypedInt)((UntypedInt)(unix.IGNBRK | unix.BRKINT) | unix.PARMRK) | unix.ISTRIP) | unix.INLCR) | unix.IGNCR) | unix.ICRNL) | (uint32)unix.IXON)));
    termios.Oflag &= unchecked((uint32)~(uint32)(unix.OPOST));
    termios.Lflag &= unchecked((uint32)~(uint32)((uint32)((UntypedInt)((UntypedInt)((UntypedInt)(unix.ECHO | unix.ECHONL) | unix.ICANON) | unix.ISIG) | (uint32)unix.IEXTEN)));
    termios.Cflag &= unchecked((uint32)~(uint32)((uint32)((uint32)unix.CSIZE | (uint32)unix.PARENB)));
    termios.Cflag |= (uint32)(unix.CS8);
    termios.Cc[unix.VMIN] = 1;
    termios.Cc[unix.VTIME] = 0;
    var errΔ1 = unix.IoctlSetTermios(fd, ioctlWriteTermios, termios); if (errΔ1 != nil) {
        return (default, errΔ1);
    }

    return (ᏑoldState, default);
}

internal static (ж<State>, error) getState(nint fd) {
    var (termios, err) = unix.IoctlGetTermios(fd, ioctlReadTermios);
    if (err != nil) {
        return (default, err);
    }

    return (Ꮡ(new State(new state(termios: termios.Value))), default);
}

internal static error restore(nint fd, ж<State> state) {
    return unix.IoctlSetTermios(fd, ioctlWriteTermios, state.of(State.Ꮡtermios));
}

internal static (nint width, nint height, error err) getSize(nint fd) {
    error err = default;

    (var ws, err) = unix.IoctlGetWinsize(fd, unix.TIOCGWINSZ);
    if (err != nil) {
        return (0, 0, err);
    }
    return ((nint)ws.Col, (nint)ws.Row, default);
}

partial struct passwordReader /*num:nint*/;

internal static (nint, error) Read⁔(/*this*/ passwordReader r, slice<byte> buf) {
    return unix.Read((nint)r, buf);
}

internal static (slice<byte>, error) readPassword(nint fd) { GoFrame ᒐ = default; try {
    var (termios, err) = unix.IoctlGetTermios(fd, ioctlReadTermios);
    if (err != nil) {
        return (default, err);
    }

    ref var newState = ref heap<unix.Termios>(termios.Value, out var ᏑnewState);
    newState.Lflag &= unchecked((uint32)~(uint32)(unix.ECHO));
    newState.Lflag |= (uint32)((uint32)((uint32)unix.ICANON | (uint32)unix.ISIG));
    newState.Iflag |= (uint32)(unix.ICRNL);
    var errΔ1 = unix.IoctlSetTermios(fd, ioctlWriteTermios, ᏑnewState); if (errΔ1 != nil) {
        return (default, errΔ1);
    }

    defer((ᴛ1, ᴛ2) => unix.IoctlSetTermios(ᴛ1, ioctlWriteTermios, ᴛ2), fd, termios, ref ᒐ);

    return readPasswordLine((passwordReader)fd);
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { ᒐ.Run(); } }

} // end term_package
