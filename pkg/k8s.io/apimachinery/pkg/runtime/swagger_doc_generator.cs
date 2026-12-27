/*
Copyright 2015 The Kubernetes Authors.

Licensed under the Apache License, Version 2.0 (the "License");
you may not use this file except in compliance with the License.
You may obtain a copy of the License at

    http://www.apache.org/licenses/LICENSE-2.0

Unless required by applicable law or agreed to in writing, software
distributed under the License is distributed on an "AS IS" BASIS,
WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either express or implied.
See the License for the specific language governing permissions and
limitations under the License.
*/

namespace go.k8s.io.apimachinery.pkg;

using bytes = bytes_package;
using fmt = fmt_package;
using ast = global::go.go.ast_package;
using doc = global::go.go.doc_package;
using parser = global::go.go.parser_package;
using token = global::go.go.token_package;
using io = io_package;
using reflect = reflect_package;
using strconv = strconv_package;
using strings = strings_package;
using errors = global::go.k8s.io.apimachinery.pkg.util.errors_package;
using global::go.go;
using global::go.k8s.io.apimachinery.pkg.util;

partial class runtime_package {

partial struct Pair {
    public @string Name, Doc;
}

partial struct KubeTypes /*[]Pair*/;

internal static ж<doc.Package> astFrom(@string filePath) {
    var fset = token.NewFileSet();
    var m = new map<@string, ж<ast.File>>();

    var (f, err) = parser.ParseFile(fset, filePath, default, parser.ParseComments);
    if (err != nil) {
        fmt.Println(err);
        return default;
    }

    m[filePath] = f;
    var (apkg, _) = ast.NewPackage(fset, m, default, nil);

    return doc.New(apkg, "", 0);
}

internal static @string fmtRawDoc(@string rawDoc) {
    ref var buffer = ref heap(new bytes.Buffer(), out var Ꮡbuffer);
    [GoFunc("fmtRawDoc.func1")] void delPrevChar() {
        if (Ꮡbuffer.Value.Len() > 0) {
            Ꮡbuffer.Value.Truncate(Ꮡbuffer.Value.Len() - 1);
        }
    }

    rawDoc = strings.Split(rawDoc, "---")[0];

    foreach (var (_, vᴛ1) in range(strings.Split(rawDoc, "\n"))) {
        var line = vᴛ1;

        line = strings.TrimRight(line, " ");
        @string leading = strings.TrimLeft(line, " ");
        switch (ᐧ) {
        case {} when len(line) is 0: {
            delPrevChar();
            buffer.WriteString("\n\n");
            break;
        }
        case {} when strings.HasPrefix(leading, "TODO"): {
            break;
        }
        case {} when strings.HasPrefix(leading, "+"): {
            break;
        }
        default: {
            if (strings.HasPrefix(line, " ") || strings.HasPrefix(line, "\t")) {
                delPrevChar();
                line = "\n"u8 + line + "\n"u8;
            } else {
                line += " "u8;
            }
            buffer.WriteString(line);
            break;
        }}

    }

    @string postDoc = strings.TrimRight(Ꮡbuffer.String(), "\n");
    postDoc = strings.Replace(postDoc, "\\\"", "\"", -1);
    postDoc = strings.Replace(postDoc, "\"", "\\\"", -1);
    postDoc = strings.Replace(postDoc, "\n", "\\n", -1);
    postDoc = strings.Replace(postDoc, "\t", "\\t", -1);

    return postDoc;
}

internal static (@string, error) fieldName(ref ast.Field field) {
    @string jsonTag = "";
    if (field.Tag != nil) {
        bool jsonTagExists = default;
        var (tagValue, err) = strconv.Unquote((~field.Tag).Value);
        if (err != nil) {
            return ("", err);
        }
        (jsonTag, jsonTagExists) = ((reflect.StructTag)tagValue).Lookup("json");
        if (field.Names == nil && jsonTagExists && (jsonTag == ""u8 || strings.HasPrefix(jsonTag, ","))) {
            return ("-", default);
        }
    }

    jsonTag = strings.Split(jsonTag, ",")[0];
    if (jsonTag == ""u8) {
        if (field.Names != nil) {
            return (field.Names[0].Name, default);
        }
        return (field.Type._<ж<ast.Ident>>().Name, default);
    }
    return (jsonTag, default);
}

partial struct bufferedLine {
    internal @string line;
    internal nint indentation;
}

partial struct buffer {
    internal slice<bufferedLine> lines;
}

internal static ж<buffer> newBuffer() {
    return Ꮡ(new buffer(
        lines: new slice<bufferedLine>(0)
    ));
}

internal static void addLine⁔(/*this*/ ref buffer b, @string line, nint indent) {
    b.lines = append(b.lines, new bufferedLine(line, indent));
}

internal static error flushLines⁔(/*this*/ ref buffer b, io.Writer w) {
    foreach (var (_, line) in range(b.lines)) {
        @string indentation = strings.Repeat("\t", line.indentation);
        @string fullLine = fmt.Sprintf("%s%s"u8, indentation, line.line);
        var (_, err) = io.WriteString(w, fullLine); if (err != nil) {
            return err;
        }
    }
    return default;
}

internal static void writeFuncHeader(ж<buffer> Ꮡb, @string structName, nint indent) {
    ref var b = ref Ꮡb.DerefOrNull();

    @string s = fmt.Sprintf("var map_%s = map[string]string {\n"u8, structName);
    b.addLine(s, indent);
}

internal static void writeFuncFooter(ж<buffer> Ꮡb, @string structName, nint indent) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.addLine("}\n", indent);

    @string s = fmt.Sprintf("func (%s) SwaggerDoc() map[string]string {\n"u8, structName);
    b.addLine(s, indent);
    s = fmt.Sprintf("return map_%s\n"u8, structName);
    b.addLine(s, indent + 1);
    b.addLine("}\n", indent);
}

internal static void writeMapBody(ж<buffer> Ꮡb, slice<Pair> kubeType, nint indent) {
    ref var b = ref Ꮡb.DerefOrNull();

    @string format = "\"%s\": \"%s\",\n";
    foreach (var (_, pair) in range(kubeType)) {
        @string s = fmt.Sprintf(format, pair.Name, pair.Doc);
        b.addLine(s, indent + 2);
    }
}

public static (slice<KubeTypes>, error) ParseDocumentationFrom(@string src) {
    slice<KubeTypes> docForTypes = default;
    slice<error> errs = default;

    var pkg = astFrom(src);

    foreach (var (_, kubType) in range(pkg.Types)) {
        var (structType, ok) = kubType.Decl.Specs[0]._<ж<ast.TypeSpec>>().Type._<ж<ast.StructType>>(ᐧ); if (ok) {
            KubeTypes ks = default;
            var evalᴛ1 = fmtRawDoc(kubType.Doc);
            ks = append(ks, new Pair(kubType.Name, evalᴛ1));

            foreach (var (_, field) in range(structType.Fields.List)) {
                var (n, err) = fieldName(ref (field).DerefOrNull()); if (err != nil) {
                    errs = append(errs, err);
                } else if (n != "-"u8) {
                    @string fieldDoc = fmtRawDoc(field.Doc.Text());
                    ks = append(ks, new Pair(n, fieldDoc));
                }
            }
            docForTypes = append(docForTypes, ks);
        }
    }

    return (docForTypes, errors.NewAggregate(errs));
}

public static error WriteSwaggerDocFunc(slice<KubeTypes> kubeTypes, io.Writer w) {
    foreach (var (_, kubeType) in range(kubeTypes)) {
        @string structName = kubeType[0].Name;
        kubeType[0].Name = "";

        var docfulTypes = new KubeTypes(0, len(kubeType));
        foreach (var (_, pair) in range<Pair>(kubeType)) {
            if (pair.Doc != ""u8) {
                docfulTypes = append(docfulTypes, pair);
            }
        }

        if (len(docfulTypes) == 0) {
            continue;
        }

        nint indent = 0;
        var buffer = newBuffer();

        writeFuncHeader(buffer, structName, indent);
        writeMapBody(buffer, docfulTypes, indent);
        writeFuncFooter(buffer, structName, indent);
        buffer.addLine("\n", 0);

        var err = buffer.flushLines(w); if (err != nil) {
            return err;
        }
    }

    return default;
}

public static (nint, error) VerifySwaggerDocsExist(slice<KubeTypes> kubeTypes, io.Writer w) {
    nint missingDocs = 0;
    var buffer = newBuffer();

    foreach (var (_, vᴛ1) in range(kubeTypes)) {
        var kubeType = vᴛ1;

        @string structName = kubeType[0].Name;
        if (kubeType[0].Doc == ""u8) {
            @string format = "Missing documentation for the struct itself: %s\n";
            @string s = fmt.Sprintf(format, structName);
            buffer.addLine(s, 0);
            missingDocs++;
        }
        kubeType = kubeType[1..];

        foreach (var (_, pair) in range<Pair>(kubeType)) {
            if (pair.Doc == ""u8) {
                @string format = "In struct: %s, field documentation is missing: %s\n";
                @string s = fmt.Sprintf(format, structName, pair.Name);
                buffer.addLine(s, 0);
                missingDocs++;
            }
        }
    }

    var err = buffer.flushLines(w); if (err != nil) {
        return (-1, err);
    }
    return (missingDocs, default);
}

} // end runtime_package
