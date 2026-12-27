// Copyright 2019 The Go Authors. All rights reserved.
// Use of this source code is governed by a BSD-style
// license that can be found in the LICENSE file.

namespace go.golang.org.x;

partial class term_package {

partial struct State {
    /*embed*/ internal state state;
}

public static bool IsTerminal(nint fd) {
    return isTerminal(fd);
}

public static (ж<State>, error) MakeRaw(nint fd) {
    return makeRaw(fd);
}

public static (ж<State>, error) GetState(nint fd) {
    return getState(fd);
}

public static error Restore(nint fd, ж<State> oldState) {
    return restore(fd, oldState);
}

public static (nint width, nint height, error err) GetSize(nint fd) {
    return getSize(fd);
}

public static (slice<byte>, error) ReadPassword(nint fd) {
    return readPassword(fd);
}

} // end term_package
