// Copyright 2011 The Go Authors. All rights reserved.
// Use of this source code is governed by a BSD-style
// license that can be found in the LICENSE file.

namespace go.golang.org.x;

using bytes = bytes_package;
using fmt = fmt_package;
using io = io_package;
using runtime = runtime_package;
using strconv = strconv_package;
using sync = sync_package;
using utf8 = unicode.utf8_package;
using unicode;

partial class term_package {

partial struct EscapeCodes {
    public slice<byte> Black, Red, Green, Yellow, Blue, Magenta, Cyan, White;
    public slice<byte> Reset;
}

[GoLazy] partial class lazyᴛvt100EscapeCodes { internal static readonly ж<EscapeCodes> Ꮡvt100EscapeCodes = new StaticBox<EscapeCodes>(new EscapeCodes(
    Black: [keyEscape, (byte)'[', (byte)'3', (byte)'0', (byte)'m'],
    Red: [keyEscape, (byte)'[', (byte)'3', (byte)'1', (byte)'m'],
    Green: [keyEscape, (byte)'[', (byte)'3', (byte)'2', (byte)'m'],
    Yellow: [keyEscape, (byte)'[', (byte)'3', (byte)'3', (byte)'m'],
    Blue: [keyEscape, (byte)'[', (byte)'3', (byte)'4', (byte)'m'],
    Magenta: [keyEscape, (byte)'[', (byte)'3', (byte)'5', (byte)'m'],
    Cyan: [keyEscape, (byte)'[', (byte)'3', (byte)'6', (byte)'m'],
    White: [keyEscape, (byte)'[', (byte)'3', (byte)'7', (byte)'m'],

    Reset: [keyEscape, (byte)'[', (byte)'0', (byte)'m']
)); }
internal static ref EscapeCodes vt100EscapeCodes => ref ((StaticBox<EscapeCodes>)Ꮡvt100EscapeCodes).ValueSlot;

partial interface History {
    void Add(@string entry);
    nint Len();
    @string At(nint idx);
}

partial struct Terminal {
    public Func<@string, nint, rune, (@string newLine, nint newPos, bool ok)> AutoCompleteCallback;
    public ж<EscapeCodes> Escape;
    internal sync.Mutex @lock;
    internal io.ReadWriter c;
    internal slice<rune> prompt;
    internal slice<rune> line;
    internal nint pos;
    internal bool echo;
    internal bool pasteActive;
    internal nint cursorX, cursorY;
    internal nint maxLine;
    internal nint termWidth, termHeight;
    internal slice<byte> outBuf;
    internal slice<byte> remainder;
    internal array<byte> inBuf = new(256);
    public History History;
    internal nint historyIndex;
    internal @string historyPending;
}

public static ж<Terminal> NewTerminal(io.ReadWriter c, @string prompt) {
    return Ꮡ(new Terminal(
        Escape: Ꮡvt100EscapeCodes,
        c: c,
        prompt: slice<rune>(prompt),
        termWidth: 80,
        termHeight: 24,
        echo: true,
        historyIndex: -1,
        History: new stRingBufferжHistory(Ꮡ(new stRingBuffer()))
    ));
}

internal static UntypedInt keyCtrlC => 3;
internal static UntypedInt keyCtrlD => 4;
internal static UntypedInt keyCtrlU => 21;
internal static UntypedInt keyEnter => /* '\r' */ 13;
internal static UntypedInt keyLF => /* '\n' */ 10;
internal static UntypedInt keyEscape => 27;
internal static UntypedInt keyBackspace => 127;
internal static UntypedInt keyUnknown => /* 0xd800 + iota */ 55303;
internal static UntypedInt keyUp => 55304;
internal static UntypedInt keyDown => 55305;
internal static UntypedInt keyLeft => 55306;
internal static UntypedInt keyRight => 55307;
internal static UntypedInt keyAltLeft => 55308;
internal static UntypedInt keyAltRight => 55309;
internal static UntypedInt keyHome => 55310;
internal static UntypedInt keyEnd => 55311;
internal static UntypedInt keyDeleteWord => 55312;
internal static UntypedInt keyDeleteLine => 55313;
internal static UntypedInt keyDelete => 55314;
internal static UntypedInt keyClearScreen => 55315;
internal static UntypedInt keyTranspose => 55316;
internal static UntypedInt keyPasteStart => 55317;
internal static UntypedInt keyPasteEnd => 55318;

internal static slice<byte> crlf = [(byte)'\r', (byte)'\n'];
internal static slice<byte> pasteStart = [keyEscape, (byte)'[', (byte)'2', (byte)'0', (byte)'0', (byte)'~'];
internal static slice<byte> pasteEnd = [keyEscape, (byte)'[', (byte)'2', (byte)'0', (byte)'1', (byte)'~'];

internal static (rune, slice<byte>) bytesToKey(slice<byte> b, bool pasteActive) {
    if (len(b) == 0) {
        return (utf8.RuneError, default);
    }

    if (!pasteActive) {
        switch (b[0]) {
        case 1: {
            return (keyHome, b[1..]);
        }
        case 2: {
            return (keyLeft, b[1..]);
        }
        case 5: {
            return (keyEnd, b[1..]);
        }
        case 6: {
            return (keyRight, b[1..]);
        }
        case 8: {
            return (keyBackspace, b[1..]);
        }
        case 11: {
            return (keyDeleteLine, b[1..]);
        }
        case 12: {
            return (keyClearScreen, b[1..]);
        }
        case 20: {
            return (keyTranspose, b[1..]);
        }
        case 23: {
            return (keyDeleteWord, b[1..]);
        }
        case 14: {
            return (keyDown, b[1..]);
        }
        case 16: {
            return (keyUp, b[1..]);
        }}

    }

    if (b[0] != keyEscape) {
        if (!utf8.FullRune(b)) {
            return (utf8.RuneError, b);
        }
        var (r, l) = utf8.DecodeRune(b);
        return (r, b.slice(l));
    }

    if (!pasteActive && len(b) >= 3 && b[0] == keyEscape && b[1] == '[') {
        switch (b[2]) {
        case (byte)'A': {
            return (keyUp, b[3..]);
        }
        case (byte)'B': {
            return (keyDown, b[3..]);
        }
        case (byte)'C': {
            return (keyRight, b[3..]);
        }
        case (byte)'D': {
            return (keyLeft, b[3..]);
        }
        case (byte)'H': {
            return (keyHome, b[3..]);
        }
        case (byte)'F': {
            return (keyEnd, b[3..]);
        }}

    }

    if (!pasteActive && len(b) >= 4 && b[0] == keyEscape && b[1] == '[' && b[2] == '3' && b[3] == '~') {
        return (keyDelete, b[4..]);
    }

    if (!pasteActive && len(b) >= 6 && b[0] == keyEscape && b[1] == '[' && b[2] == '1' && b[3] == ';' && b[4] == '3') {
        switch (b[5]) {
        case (byte)'C': {
            return (keyAltRight, b[6..]);
        }
        case (byte)'D': {
            return (keyAltLeft, b[6..]);
        }}

    }

    if (!pasteActive && len(b) >= 6 && bytes.Equal(b[..6], pasteStart)) {
        return (keyPasteStart, b[6..]);
    }

    if (pasteActive && len(b) >= 6 && bytes.Equal(b[..6], pasteEnd)) {
        return (keyPasteEnd, b[6..]);
    }

    foreach (var (i, c) in range(b[0..])) {
        if (c >= 'a' && c <= 'z' || c >= 'A' && c <= 'Z' || c == '~') {
            return (keyUnknown, b.slice(i + 1));
        }
    }

    return (utf8.RuneError, b);
}

internal static void queue⁔(/*this*/ ref Terminal t, slice<rune> data) {
    t.outBuf = appendꓸꓸꓸ(t.outBuf, slice<byte>((@string)data));
}

internal static slice<rune> space = [' '];

internal static bool isPrintable(rune key) {
    var isInSurrogateArea = key >= 0xd800 && key <= 0xdbff;
    return key >= 32 && !isInSurrogateArea;
}

internal static void moveCursorToPos⁔(/*this*/ ref Terminal t, nint pos) {
    if (!t.echo) {
        return;
    }

    nint x = visualLength(t.prompt) + pos;
    nint y = quo(x, t.termWidth);
    x = rem(x, t.termWidth);

    nint up = 0;
    if (y < t.cursorY) {
        up = t.cursorY - y;
    }

    nint down = 0;
    if (y > t.cursorY) {
        down = y - t.cursorY;
    }

    nint left = 0;
    if (x < t.cursorX) {
        left = t.cursorX - x;
    }

    nint right = 0;
    if (x > t.cursorX) {
        right = x - t.cursorX;
    }

    t.cursorX = x;
    t.cursorY = y;
    t.move(up, down, left, right);
}

internal static void move⁔(/*this*/ ref Terminal t, nint up, nint down, nint left, nint right) {
    var m = slice<rune>([]);

    if (up == 1) {
        m = append(m, (rune)(keyEscape), (rune)'[', (rune)'A');
    } else if (up > 1) {
        m = append(m, (rune)(keyEscape), (rune)'[');
        m = appendꓸꓸꓸ(m, slice<rune>(strconv.Itoa(up)));
        m = append(m, (rune)'A');
    }

    if (down == 1) {
        m = append(m, (rune)(keyEscape), (rune)'[', (rune)'B');
    } else if (down > 1) {
        m = append(m, (rune)(keyEscape), (rune)'[');
        m = appendꓸꓸꓸ(m, slice<rune>(strconv.Itoa(down)));
        m = append(m, (rune)'B');
    }

    if (right == 1) {
        m = append(m, (rune)(keyEscape), (rune)'[', (rune)'C');
    } else if (right > 1) {
        m = append(m, (rune)(keyEscape), (rune)'[');
        m = appendꓸꓸꓸ(m, slice<rune>(strconv.Itoa(right)));
        m = append(m, (rune)'C');
    }

    if (left == 1) {
        m = append(m, (rune)(keyEscape), (rune)'[', (rune)'D');
    } else if (left > 1) {
        m = append(m, (rune)(keyEscape), (rune)'[');
        m = appendꓸꓸꓸ(m, slice<rune>(strconv.Itoa(left)));
        m = append(m, (rune)'D');
    }

    t.queue(m);
}

internal static void clearLineToRight⁔(/*this*/ ref Terminal t) {
    var op = slice<rune>([keyEscape, '[', 'K']);
    t.queue(op);
}

internal static UntypedInt maxLineLength => 4096;

internal static void setLine⁔(/*this*/ ref Terminal t, slice<rune> newLine, nint newPos) {
    if (t.echo) {
        t.moveCursorToPos(0);
        t.writeLine(newLine);
        for (nint i = len(newLine); i < len(t.line); i++) {
            t.writeLine(space);
        }
        t.moveCursorToPos(newPos);
    }
    t.line = newLine;
    t.pos = newPos;
}

internal static void advanceCursor⁔(/*this*/ ref Terminal t, nint places) {
    t.cursorX += places;
    t.cursorY += quo(t.cursorX, t.termWidth);
    if (t.cursorY > t.maxLine) {
        t.maxLine = t.cursorY;
    }
    t.cursorX = rem(t.cursorX, t.termWidth);

    if (places > 0 && t.cursorX == 0) {
        t.outBuf = append(t.outBuf, (byte)'\r', (byte)'\n');
    }
}

internal static void eraseNPreviousChars⁔(/*this*/ ref Terminal t, nint n) {
    if (n == 0) {
        return;
    }

    if (t.pos < n) {
        n = t.pos;
    }
    t.pos -= n;
    t.moveCursorToPos(t.pos);

    copy(t.line.slice(t.pos), t.line.slice(n + t.pos));
    t.line = t.line.slice(0, len(t.line) - n);
    if (t.echo) {
        t.writeLine(t.line.slice(t.pos));
        for (nint i = 0; i < n; i++) {
            t.queue(space);
        }
        t.advanceCursor(n);
        t.moveCursorToPos(t.pos);
    }
}

internal static nint countToLeftWord⁔(/*this*/ ref Terminal t) {
    if (t.pos == 0) {
        return 0;
    }

    nint pos = t.pos - 1;
    while (pos > 0) {
        if (t.line[pos] != ' ') {
            break;
        }
        pos--;
    }
    while (pos > 0) {
        if (t.line[pos] == ' ') {
            pos++;
            break;
        }
        pos--;
    }

    return t.pos - pos;
}

internal static nint countToRightWord⁔(/*this*/ ref Terminal t) {
    nint pos = t.pos;
    while (pos < len(t.line)) {
        if (t.line[pos] == ' ') {
            break;
        }
        pos++;
    }
    while (pos < len(t.line)) {
        if (t.line[pos] != ' ') {
            break;
        }
        pos++;
    }
    return pos - t.pos;
}

internal static nint visualLength(slice<rune> runes) {
    var inEscapeSeq = false;
    nint length = 0;

    foreach (var (_, r) in range(runes)) {
        switch (ᐧ) {
        case {} when inEscapeSeq: {
            if ((r >= 'a' && r <= 'z') || (r >= 'A' && r <= 'Z')) {
                inEscapeSeq = false;
            }
            break;
        }
        case {} when r is '\x1b': {
            inEscapeSeq = true;
            break;
        }
        default: {
            length++;
            break;
        }}

    }

    return length;
}

internal static (@string, bool) historyAt⁔(/*this*/ ж<Terminal> Ꮡt, nint idx) { GoFrame ᒐ = default; bool ᒐd1 = false; try {
    ref var t = ref Ꮡt.DerefOrNull();

    t.@lock.Unlock();
    /* defer t.lock.Lock() */ ᒐd1 = true;
    if (idx < 0 || idx >= t.History.Len()) {
        return ("", false);
    }
    return (t.History.At(idx), true);
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { if (ᒐd1) Ꮡt.DerefOrNull().@lock.Lock(); ᒐ.Run(); } }

internal static void historyAdd⁔(/*this*/ ж<Terminal> Ꮡt, @string entry) { GoFrame ᒐ = default; bool ᒐd1 = false; try {
    ref var t = ref Ꮡt.DerefOrNull();

    t.@lock.Unlock();
    /* defer t.lock.Lock() */ ᒐd1 = true;
    t.History.Add(entry);
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { if (ᒐd1) Ꮡt.DerefOrNull().@lock.Lock(); ᒐ.Run(); } }

internal static (@string line, bool ok) handleKey⁔(/*this*/ ж<Terminal> Ꮡt, rune key) {
    @string line = default;
    bool ok = default;
    ref var t = ref Ꮡt.DerefOrNull();

    if (t.pasteActive && key != keyEnter && key != keyLF) {
        t.addKeyToLine(key);
        return (line, ok);
    }

    switch (key) {
    case var ᴛ when ᴛ == keyBackspace: {
        if (t.pos == 0) {
            return (line, ok);
        }
        t.eraseNPreviousChars(1);
        break;
    }
    case var ᴛ when ᴛ == keyAltLeft: {
        var evalᴛ1 = t.countToLeftWord();
        t.pos -= evalᴛ1;
        t.moveCursorToPos(t.pos);
        break;
    }
    case var ᴛ when ᴛ == keyAltRight: {
        var evalᴛ2 = t.countToRightWord();
        t.pos += evalᴛ2;
        t.moveCursorToPos(t.pos);
        break;
    }
    case var ᴛ when ᴛ == keyLeft: {
        if (t.pos == 0) {
            return (line, ok);
        }
        t.pos--;
        t.moveCursorToPos(t.pos);
        break;
    }
    case var ᴛ when ᴛ == keyRight: {
        if (t.pos == len(t.line)) {
            return (line, ok);
        }
        t.pos++;
        t.moveCursorToPos(t.pos);
        break;
    }
    case var ᴛ when ᴛ == keyHome: {
        if (t.pos == 0) {
            return (line, ok);
        }
        t.pos = 0;
        t.moveCursorToPos(t.pos);
        break;
    }
    case var ᴛ when ᴛ == keyEnd: {
        if (t.pos == len(t.line)) {
            return (line, ok);
        }
        t.pos = len(t.line);
        t.moveCursorToPos(t.pos);
        break;
    }
    case var ᴛ when ᴛ == keyUp: {
        var (entry, okΔ4) = Ꮡt.historyAt(t.historyIndex + 1);
        if (!okΔ4) {
            return ("", false);
        }
        if (t.historyIndex == -1) {
            t.historyPending = (@string)t.line;
        }
        t.historyIndex++;
        var runes = slice<rune>(entry);
        t.setLine(runes, len(runes));
        break;
    }
    case var ᴛ when ᴛ == keyDown: {
        switch (t.historyIndex) {
        case var ᴛ2 when ᴛ2 == -1: {
            return (line, ok);
        }
        case 0: {
            var runes = slice<rune>(t.historyPending);
            t.setLine(runes, len(runes));
            t.historyIndex--;
            break;
        }
        default: {
            var (entry, okΔ6) = Ꮡt.historyAt(t.historyIndex - 1);
            if (okΔ6) {
                t.historyIndex--;
                var runes = slice<rune>(entry);
                t.setLine(runes, len(runes));
            }
            break;
        }}

        break;
    }
    case var ᴛ when ᴛ == keyEnter || ᴛ == keyLF: {
        t.moveCursorToPos(len(t.line));
        t.queue(slice<rune>((@string)"\r\n"));
        line = (@string)t.line;
        ok = true;
        t.line = t.line[..0];
        t.pos = 0;
        t.cursorX = 0;
        t.cursorY = 0;
        t.maxLine = 0;
        break;
    }
    case var ᴛ when ᴛ == keyDeleteWord: {
        t.eraseNPreviousChars(t.countToLeftWord());
        break;
    }
    case var ᴛ when ᴛ == keyDeleteLine: {
        for (nint i = t.pos; i < len(t.line); i++) {
            t.queue(space);
            t.advanceCursor(1);
        }
        t.line = t.line.slice(0, t.pos);
        t.moveCursorToPos(t.pos);
        break;
    }
    case var ᴛ when ᴛ == keyCtrlD || ᴛ == keyDelete: {
        if (t.pos < len(t.line)) {
            t.pos++;
            t.eraseNPreviousChars(1);
        }
        break;
    }
    case var ᴛ when ᴛ == keyCtrlU: {
        t.eraseNPreviousChars(t.pos);
        break;
    }
    case var ᴛ when ᴛ == keyTranspose: {
        if (len(t.line) < 2 || t.pos < 1) {
            return (line, ok);
        }
        nint swap = t.pos;
        if (swap == len(t.line)) {
            swap--;
        }
        (t.line[swap - 1], t.line[swap]) = (t.line[swap], t.line[swap - 1]);
        if (t.pos < len(t.line)) {
            t.pos++;
        }
        if (t.echo) {
            t.moveCursorToPos(swap - 1);
            t.writeLine(t.line.slice(swap - 1));
            t.moveCursorToPos(t.pos);
        }
        break;
    }
    case var ᴛ when ᴛ == keyClearScreen: {
        t.queue(slice<rune>((@string)"\x1b[2J\x1b[H"));
        t.queue(t.prompt);
        (t.cursorX, t.cursorY) = (0, 0);
        t.advanceCursor(visualLength(t.prompt));
        t.setLine(t.line, t.pos);
        break;
    }
    default: {
        if (t.AutoCompleteCallback != nil) {
            @string prefix = (@string)(t.line.slice(0, t.pos));
            @string suffix = (@string)(t.line.slice(t.pos));

            t.@lock.Unlock();
            var (newLine, newPos, completeOk) = t.AutoCompleteCallback(prefix + suffix, len(prefix), key);
            t.@lock.Lock();

            if (completeOk) {
                t.setLine(slice<rune>(newLine), utf8.RuneCount(slice<byte>(newLine).slice(0, newPos)));
                return (line, ok);
            }
        }
        if (!isPrintable(key)) {
            return (line, ok);
        }
        if (len(t.line) == maxLineLength) {
            return (line, ok);
        }
        t.addKeyToLine(key);
        break;
    }}

    return (line, ok);
}

internal static void addKeyToLine⁔(/*this*/ ref Terminal t, rune key) {
    if (len(t.line) == cap(t.line)) {
        var newLine = new slice<rune>(len(t.line), 2 * (1 + len(t.line)));
        copy(newLine, t.line);
        t.line = newLine;
    }
    t.line = t.line.slice(0, len(t.line) + 1);
    copy(t.line.slice(t.pos + 1), t.line.slice(t.pos));
    t.line[t.pos] = key;
    if (t.echo) {
        t.writeLine(t.line.slice(t.pos));
    }
    t.pos++;
    t.moveCursorToPos(t.pos);
}

internal static void writeLine⁔(/*this*/ ref Terminal t, slice<rune> line) {
    while (len(line) != 0) {
        nint remainingOnLine = t.termWidth - t.cursorX;
        nint todo = len(line);
        if (todo > remainingOnLine) {
            todo = remainingOnLine;
        }
        t.queue(line.slice(0, todo));
        t.advanceCursor(visualLength(line.slice(0, todo)));
        line = line.slice(todo);
    }
}

internal static (nint n, error err) writeWithCRLF(io.Writer w, slice<byte> buf) {
    nint n = default;
    error err = default;

    while (len(buf) > 0) {
        nint i = bytes.IndexByte(buf, (byte)'\n');
        nint todo = len(buf);
        if (i >= 0) {
            todo = i;
        }

        nint nn = default;
        (nn, err) = w.Write(buf.slice(0, todo));
        n += nn;
        if (err != nil) {
            return (n, err);
        }
        buf = buf.slice(todo);

        if (i >= 0) {
            (_, err) = w.Write(crlf); if (err != nil) {
                return (n, err);
            }
            n++;
            buf = buf[1..];
        }
    }

    return (n, default);
}

internal static (nint n, error err) Write⁔(/*this*/ ж<Terminal> Ꮡt, slice<byte> buf) { nint n = default; error err = default; GoFrame ᒐ = default; try {
    ref var t = ref Ꮡt.DerefOrNull();

    t.@lock.Lock();
    defer(Ꮡt.Ꮡlock.Unlock, ref ᒐ);

    if (t.cursorX == 0 && t.cursorY == 0) {
        (n, err) = writeWithCRLF(t.c, buf); goto ᒐdone;
    }

    t.move(0, 0, t.cursorX, 0);
    t.cursorX = 0;
    t.clearLineToRight();

    while (t.cursorY > 0) {
        t.move(1, 0, 0, 0);
        t.cursorY--;
        t.clearLineToRight();
    }

    (_, err) = t.c.Write(t.outBuf); if (err != nil) {
        goto ᒐdone;
    }
    t.outBuf = t.outBuf[..0];

    (n, err) = writeWithCRLF(t.c, buf); if (err != nil) {
        goto ᒐdone;
    }

    t.writeLine(t.prompt);
    if (t.echo) {
        t.writeLine(t.line);
    }

    t.moveCursorToPos(t.pos);

    (_, err) = t.c.Write(t.outBuf); if (err != nil) {
        goto ᒐdone;
    }
    t.outBuf = t.outBuf[..0];
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { ᒐ.Run(); } ᒐdone: return (n, err); }

internal static (@string line, error err) ReadPassword⁔(/*this*/ ж<Terminal> Ꮡt, @string prompt) { @string line = default; error err = default; GoFrame ᒐ = default; try {
    ref var t = ref Ꮡt.DerefOrNull();

    t.@lock.Lock();
    defer(Ꮡt.Ꮡlock.Unlock, ref ᒐ);

    var oldPrompt = t.prompt;
    t.prompt = slice<rune>(prompt);
    t.echo = false;
    var oldAutoCompleteCallback = t.AutoCompleteCallback;
    t.AutoCompleteCallback = default;
    var oldAutoCompleteCallbackʗ1 = oldAutoCompleteCallback;
    defer([GoFunc("(*Terminal).ReadPassword.func1")] () => {
        Ꮡt.Value.AutoCompleteCallback = oldAutoCompleteCallbackʗ1;
    }, ref ᒐ);

    (line, err) = Ꮡt.readLine();

    t.prompt = oldPrompt;
    t.echo = true;
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { ᒐ.Run(); } return (line, err); }

internal static (@string line, error err) ReadLine⁔(/*this*/ ж<Terminal> Ꮡt) { @string line = default; error err = default; GoFrame ᒐ = default; try {
    ref var t = ref Ꮡt.DerefOrNull();

    t.@lock.Lock();
    defer(Ꮡt.Ꮡlock.Unlock, ref ᒐ);

    (line, err) = Ꮡt.readLine();
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { ᒐ.Run(); } return (line, err); }

internal static (@string line, error err) readLine⁔(/*this*/ ж<Terminal> Ꮡt) {
    @string line = default;
    error err = default;
    ref var t = ref Ꮡt.DerefOrNull();

    if (t.cursorX == 0 && t.cursorY == 0) {
        t.writeLine(t.prompt);
        t.c.Write(t.outBuf);
        t.outBuf = t.outBuf[..0];
    }

    var lineIsPasted = t.pasteActive;

    for (;;) {
        var rest = t.remainder;
        var lineOk = false;
        while (!lineOk) {
            rune key = default;
            (key, rest) = bytesToKey(rest, t.pasteActive);
            if (key == utf8.RuneError) {
                break;
            }
            if (!t.pasteActive) {
                if (key == keyCtrlD) {
                    if (len(t.line) == 0) {
                        return ("", io.EOF);
                    }
                }
                if (key == keyCtrlC) {
                    return ("", io.EOF);
                }
                if (key == keyPasteStart) {
                    t.pasteActive = true;
                    if (len(t.line) == 0) {
                        lineIsPasted = true;
                    }
                    continue;
                }
            } else if (key == keyPasteEnd) {
                t.pasteActive = false;
                continue;
            }
            if (!t.pasteActive) {
                lineIsPasted = false;
            }
            if (key == keyEnter && len(rest) > 0 && rest[0] == keyLF) {
                rest = rest[1..];
            }
            (line, lineOk) = Ꮡt.handleKey(key);
        }
        if (len(rest) > 0) {
            nint nΔ1 = copy(t.inBuf[..], rest);
            t.remainder = t.inBuf.slice(0, nΔ1);
        } else {
            t.remainder = default;
        }
        t.c.Write(t.outBuf);
        t.outBuf = t.outBuf[..0];
        if (lineOk) {
            if (t.echo) {
                t.historyIndex = -1;
                Ꮡt.historyAdd(line);
            }
            if (lineIsPasted) {
                err = ErrPasteIndicator;
            }
            return (line, err);
        }

        var readBuf = t.inBuf.slice(len(t.remainder));
        nint n = default;

        t.@lock.Unlock();
        (n, err) = t.c.Read(readBuf);
        t.@lock.Lock();

        if (err != nil) {
            return (line, err);
        }

        t.remainder = t.inBuf.slice(0, n + len(t.remainder));
    }
}

internal static void SetPrompt⁔(/*this*/ ж<Terminal> Ꮡt, @string prompt) { GoFrame ᒐ = default; bool ᒐd1 = false; try {
    ref var t = ref Ꮡt.DerefOrNull();

    t.@lock.Lock();
    /* defer t.lock.Unlock() */ ᒐd1 = true;

    t.prompt = slice<rune>(prompt);
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { if (ᒐd1) Ꮡt.DerefOrNull().@lock.Unlock(); ᒐ.Run(); } }

internal static void clearAndRepaintLinePlusNPrevious⁔(/*this*/ ref Terminal t, nint numPrevLines) {
    t.move(t.cursorY, 0, t.cursorX, 0);
    (t.cursorX, t.cursorY) = (0, 0);
    t.clearLineToRight();
    while (t.cursorY < numPrevLines) {
        t.move(0, 1, 0, 0);
        t.cursorY++;
        t.clearLineToRight();
    }
    t.move(t.cursorY, 0, 0, 0);
    (t.cursorX, t.cursorY) = (0, 0);

    t.queue(t.prompt);
    t.advanceCursor(visualLength(t.prompt));
    t.writeLine(t.line);
    t.moveCursorToPos(t.pos);
}

internal static error SetSize⁔(/*this*/ ж<Terminal> Ꮡt, nint width, nint height) { GoFrame ᒐ = default; bool ᒐd1 = false; try {
    ref var t = ref Ꮡt.DerefOrNull();

    t.@lock.Lock();
    /* defer t.lock.Unlock() */ ᒐd1 = true;

    if (width == 0) {
        width = 1;
    }

    nint oldWidth = t.termWidth;
    (t.termWidth, t.termHeight) = (width, height);

    switch (ᐧ) {
    case {} when width == oldWidth: {
        return default;
    }
    case {} when len(t.line) == 0 && t.cursorX == 0 && t.cursorY == 0: {
        return default;
    }
    case {} when width < oldWidth: {
        if (t.cursorX >= t.termWidth) {
            t.cursorX = t.termWidth - 1;
        }
        t.cursorY *= 2;
        t.clearAndRepaintLinePlusNPrevious(t.maxLine * 2);
        break;
    }
    case {} when width > oldWidth: {
        t.clearAndRepaintLinePlusNPrevious(t.maxLine);
        break;
    }}

    var (_, err) = t.c.Write(t.outBuf);
    t.outBuf = t.outBuf[..0];
    return err;
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { if (ᒐd1) Ꮡt.DerefOrNull().@lock.Unlock(); ᒐ.Run(); } }

public partial struct pasteIndicatorError {
}

internal static @string Error⁔(/*this*/ pasteIndicatorError _) {
    return "terminal: ErrPasteIndicator not correctly handled";
}

public static readonly ж<pasteIndicatorError> ᏑErrPasteIndicator = new StaticBox<pasteIndicatorError>(new pasteIndicatorError());
public static ref pasteIndicatorError ErrPasteIndicator => ref ((StaticBox<pasteIndicatorError>)ᏑErrPasteIndicator).ValueSlot;

internal static void SetBracketedPasteMode⁔(/*this*/ ref Terminal t, bool on) {
    if (on) {
        io.WriteString(t.c, "\x1b[?2004h");
    } else {
        io.WriteString(t.c, "\x1b[?2004l");
    }
}

partial struct stRingBuffer {
    internal slice<@string> entries;
    internal nint max;
    internal nint head;
    internal nint size;
}

internal static void Add⁔(/*this*/ ref stRingBuffer s, @string a) {
    if (s.entries == nil) {
        const nint defaultNumEntries = 100;
        s.entries = new slice<@string>(defaultNumEntries);
        s.max = defaultNumEntries;
    }

    s.head = rem((s.head + 1), s.max);
    s.entries[s.head] = a;
    if (s.size < s.max) {
        s.size++;
    }
}

internal static nint Len⁔(/*this*/ ref stRingBuffer s) {
    return s.size;
}

internal static @string At⁔(/*this*/ ref stRingBuffer s, nint n) {
    if (n < 0 || n >= s.size) {
        throw panic(fmt.Sprintf("term: history index [%d] out of range [0,%d)"u8, n, s.size));
    }
    nint index = s.head - n;
    if (index < 0) {
        index += s.max;
    }
    return s.entries[index];
}

internal static (slice<byte>, error) readPasswordLine(io.Reader reader) {
    array<byte> buf = new(1);
    slice<byte> ret = default;

    for (;;) {
        var (n, err) = reader.Read(buf[..]);
        if (n > 0) {
            switch (buf[0]) {
            case (byte)'\b': {
                if (len(ret) > 0) {
                    ret = ret.slice(0, len(ret) - 1);
                }
                break;
            }
            case (byte)'\n': {
                if (runtime.GOOS != "windows"u8) {
                    return (ret, default);
                }
                break;
            }
            case (byte)'\r': {
                if (runtime.GOOS == "windows"u8) {
                    return (ret, default);
                }
                break;
            }
            default: {
                ret = append(ret, buf[0]);
                break;
            }}

            continue;
        }
        if (err != nil) {
            if (AreEqual(err, io.EOF) && len(ret) > 0) {
                return (ret, default);
            }
            return (ret, err);
        }
    }
}

} // end term_package
