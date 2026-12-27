// Copyright 2011 The Go Authors. All rights reserved.
// Use of this source code is governed by a BSD-style
// license that can be found in the LICENSE file.

namespace go.golang.org.x.net;

using bufio = bufio_package;
using errors = errors_package;
using fmt = fmt_package;
using io = io_package;
using strings = strings_package;

partial class html_package {

partial interface writer :
    io.Writer,
    io.ByteWriter,
    io.StringWriter
{
}

public static error Render(io.Writer w, ж<Node> n) {
    var (x, ok) = w._<writer>(ᐧ); if (ok) {
        return render(x, ref (n).DerefOrNull());
    }
    var buf = bufio.NewWriter(w);
    var err = render(new bufio_Writerжwriter(buf), ref (n).DerefOrNull()); if (err != nil) {
        return err;
    }
    return buf.Flush();
}

internal static error plaintextAbort = errors.New("html: internal error (plaintext abort)");

internal static error render(writer w, ref Node n) {
    var err = render1(w, ref n);
    if (AreEqual(err, plaintextAbort)) {
        err = default;
    }
    return err;
}

internal static error render1(writer w, ref Node n) {
    switch (n.Type) {
    case var ᴛ when ᴛ == ErrorNode: {
        return errors.New("html: cannot render an ErrorNode node");
    }
    case var ᴛ when ᴛ == TextNode: {
        return escape(w, n.Data);
    }
    case var ᴛ when ᴛ == DocumentNode: {
        for (var c = n.FirstChild; c != nil; c = c.NextSibling) {
            var err = render1(w, ref (c).DerefOrNull()); if (err != nil) {
                return err;
            }
        }
        return default;
    }
    case var ᴛ when ᴛ == ElementNode: {
        break;
    }
    case var ᴛ when ᴛ == CommentNode: {
        {
            var (_, err) = w.WriteString("<!--"); if (err != nil) {
                return err;
            }
        }
        {
            var err = escapeComment(w, n.Data); if (err != nil) {
                return err;
            }
        }
        {
            var (_, err) = w.WriteString("-->"); if (err != nil) {
                return err;
            }
        }
        return default;
    }
    case var ᴛ when ᴛ == DoctypeNode: {
        {
            var (_, err) = w.WriteString("<!DOCTYPE "); if (err != nil) {
                return err;
            }
        }
        {
            var err = escape(w, n.Data); if (err != nil) {
                return err;
            }
        }
        if (n.Attr != nil) {
            @string p = default, s = default;
            foreach (var (_, a) in range(n.Attr)) {
                var exprᴛ2 = a.Key;
                switch (ᐧ) {
                case {} when exprᴛ2 == "public"u8: {
                    p = a.Val;
                    break;
                }
                case {} when exprᴛ2 == "system"u8: {
                    s = a.Val;
                    break;
                }}

            }
            if (p != ""u8) {
                {
                    var (_, err) = w.WriteString(" PUBLIC "); if (err != nil) {
                        return err;
                    }
                }
                {
                    var err = writeDoctypeQuoted(w, p); if (err != nil) {
                        return err;
                    }
                }
                if (s != ""u8) {
                    {
                        var err = w.WriteByte((byte)' '); if (err != nil) {
                            return err;
                        }
                    }
                    {
                        var err = writeDoctypeQuoted(w, s); if (err != nil) {
                            return err;
                        }
                    }
                }
            } else if (s != ""u8) {
                {
                    var (_, err) = w.WriteString(" SYSTEM "); if (err != nil) {
                        return err;
                    }
                }
                {
                    var err = writeDoctypeQuoted(w, s); if (err != nil) {
                        return err;
                    }
                }
            }
        }
        return w.WriteByte((byte)'>');
    }
    case var ᴛ when ᴛ == RawNode: {
        var (_, err) = w.WriteString(n.Data);
        return err;
    }
    default: {
        return errors.New("html: unknown node type");
    }}

    {
        var err = w.WriteByte((byte)'<'); if (err != nil) {
            return err;
        }
    }
    {
        var (_, err) = w.WriteString(n.Data); if (err != nil) {
            return err;
        }
    }
    foreach (var (_, a) in range(n.Attr)) {
        {
            var err = w.WriteByte((byte)' '); if (err != nil) {
                return err;
            }
        }
        if (a.Namespace != ""u8) {
            {
                var (_, err) = w.WriteString(a.Namespace); if (err != nil) {
                    return err;
                }
            }
            {
                var err = w.WriteByte((byte)':'); if (err != nil) {
                    return err;
                }
            }
        }
        {
            var (_, err) = w.WriteString(a.Key); if (err != nil) {
                return err;
            }
        }
        {
            var (_, err) = w.WriteString(@"="""); if (err != nil) {
                return err;
            }
        }
        {
            var err = escape(w, a.Val); if (err != nil) {
                return err;
            }
        }
        {
            var err = w.WriteByte((byte)'"'); if (err != nil) {
                return err;
            }
        }
    }
    if (voidElements[n.Data]) {
        if (n.FirstChild != nil) {
            return fmt.Errorf("html: void element <%s> has child nodes"u8, n.Data);
        }
        var (_, err) = w.WriteString("/>");
        return err;
    }
    {
        var err = w.WriteByte((byte)'>'); if (err != nil) {
            return err;
        }
    }

    {
        var c = n.FirstChild; if (c != nil && c.Type == TextNode && strings.HasPrefix(c.Data, "\n")) {
            var exprᴛ3 = n.Data;
            switch (ᐧ) {
            case {} when exprᴛ3 == "pre"u8 || exprᴛ3 == "listing"u8 || exprᴛ3 == "textarea"u8: {
                var err = w.WriteByte((byte)'\n'); if (err != nil) {
                    return err;
                }
                break;
            }}

        }
    }

    if (childTextNodesAreLiteral(ref n)) {
        for (var c = n.FirstChild; c != nil; c = c.NextSibling) {
            if (c.Type == TextNode) {
                var (_, err) = w.WriteString(c.Data); if (err != nil) {
                    return err;
                }
            } else {
                var err = render1(w, ref (c).DerefOrNull()); if (err != nil) {
                    return err;
                }
            }
        }
        if (n.Data == "plaintext"u8) {
            return plaintextAbort;
        }
    } else {
        for (var c = n.FirstChild; c != nil; c = c.NextSibling) {
            var err = render1(w, ref (c).DerefOrNull()); if (err != nil) {
                return err;
            }
        }
    }

    {
        var (_, err) = w.WriteString("</"); if (err != nil) {
            return err;
        }
    }
    {
        var (_, err) = w.WriteString(n.Data); if (err != nil) {
            return err;
        }
    }
    return w.WriteByte((byte)'>');
}

internal static bool childTextNodesAreLiteral(ref Node n) {
    if (n.Namespace != ""u8) {
        return false;
    }

    var exprᴛ1 = n.Data;
    switch (ᐧ) {
    case {} when exprᴛ1 == "iframe"u8 || exprᴛ1 == "noembed"u8 || exprᴛ1 == "noframes"u8 || exprᴛ1 == "noscript"u8 || exprᴛ1 == "plaintext"u8 || exprᴛ1 == "script"u8 || exprᴛ1 == "style"u8 || exprᴛ1 == "xmp"u8: {
        for (var p = n.Parent; p != nil; p = p.Parent) {
            if (p.Namespace != ""u8) {
                if (!htmlIntegrationPoint(ref (p).DerefOrNull())) {
                    return false;
                }
                break;
            }
        }

        return true;
    }
    default: {
        return false;
    }}

}

internal static partial error writeDoctypeQuoted(writer w, @string s) {
    byte q = (byte)'"';
    if (strings.Contains(s, @"""")) {
        if (strings.Contains(s, @"'")) {
            return errors.New("doctype contains both quote types, cannot be safely rendered");
        }
        q = (byte)'\'';
    }
    {
        var err = w.WriteByte(q); if (err != nil) {
            return err;
        }
    }
    {
        var (_, err) = w.WriteString(strings.ReplaceAll(s, ">", "&gt;")); if (err != nil) {
            return err;
        }
    }
    {
        var err = w.WriteByte(q); if (err != nil) {
            return err;
        }
    }
    return default;
}

[GoLazy] partial class lazyᴛvoidElements { internal static map<@string, bool> voidElements = new map<@string, bool>{
    ["area"] = true,
    ["base"] = true,
    ["br"] = true,
    ["col"] = true,
    ["embed"] = true,
    ["hr"] = true,
    ["img"] = true,
    ["input"] = true,
    ["keygen"] = true,
    ["link"] = true,
    ["meta"] = true,
    ["param"] = true,
    ["source"] = true,
    ["track"] = true,
    ["wbr"] = true
}; }

} // end html_package
