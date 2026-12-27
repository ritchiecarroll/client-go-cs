namespace go.k8s.io.kube_openapi.pkg;

using rand = math.rand_package;
using strings = strings_package;
using randfill = sigs.k8s.io.randfill_package;
using spec = global::go.k8s.io.kube_openapi.pkg.validation.spec_package;
using global::go.k8s.io.kube_openapi.pkg.validation;
using math;
using sigs.k8s.io;

partial class spec3_package {

internal static UntypedInt refChance => 3;

internal static readonly @string alphaNumChars = "0123456789abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ"u8;

internal static @string randAlphanumString() {
    var arr = new slice<@string>(rand.Intn(10) + 5);
    for (nint i = 0; i < len(arr); i++) {
        arr[i] = (@string)alphaNumChars[rand.Intn(len(alphaNumChars))];
    }
    return strings.Join(arr, "");
}

[GoLazy] partial class lazyᴛOpenAPIV3FuzzFuncs { public static readonly ж<slice<any>> ᏑOpenAPIV3FuzzFuncs = new StaticBox<slice<any>>(new any[]{
    [GoFunc("init.func1")] (ж<@string> s, randfill.Continue c) => {
        @string str = randAlphanumString();
        s.Value = str;
    },
    [GoFunc("init.func2")] (ж<OpenAPI> o, randfill.Continue c) => {
        c.FillNoCustom(o.OrTypedNil());
        o.Version = "3.0.0";
        foreach (var (i, val) in range(o.SecurityRequirement)) {
            if (val == nil) {
                o.SecurityRequirement[i] = new map<@string, slice<@string>>();
            }

            foreach (var (k, v) in val) {
                if (v == nil) {
                    val[k] = new slice<@string>(0);
                }
            }
        }
    },
    [GoFunc("init.func3")] (ж<any> r, randfill.Continue c) => {
        switch (c.Rand.Intn(3)) {
        case 0: {
            r.ValueSlot = default;
            break;
        }
        case 1: {
            @string n = c.String(0) + "x"u8;
            r.ValueSlot = n;
            break;
        }
        case 2: {
            var n = c.Rand.Float64();
            r.ValueSlot = n;
            break;
        }}

    },
    [GoFunc("init.func4")] (ж<ж<spec.Info>> v, randfill.Continue c) => {
        v.ValueSlot = Ꮡ(new spec.Info());
        c.FillNoCustom(v.ValueSlot.OrTypedNil());
        var evalᴛ1 = c.String(0);
        (v.ValueSlot).Title = evalᴛ1 + "x"u8;
    },
    [GoFunc("init.func5")] (ж<Paths> v, randfill.Continue c) => {
        c.Fill(v.ᏑVendorExtensible);
        nint num = c.Rand.Intn(5);
        if (num > 0) {
            v.ΔPaths = new map<@string, ж<Path>>();
        }
        for (nint i = 0; i < num; i++) {
            ref var val = ref heap<Path>(new Path(), out var Ꮡval);
            c.Fill(Ꮡval);
            var evalᴛ2 = c.String(0);
            v.ΔPaths["/"u8 + evalᴛ2] = Ꮡval;
        }
    },
    [GoFunc("init.func6")] (ж<SecurityScheme> v, randfill.Continue c) => {
        if (c.Rand.Intn(refChance) == 0) {
            c.Fill(v.ᏑRefable);
            return;
        }
        switch (c.Rand.Intn(4)) {
        case 0: {
            v.Type = "apiKey";
            v.Name = c.String(0) + "x"u8;
            switch (c.Rand.Intn(3)) {
            case 0: {
                v.In = "query";
                break;
            }
            case 1: {
                v.In = "header";
                break;
            }
            case 2: {
                v.In = "cookie";
                break;
            }}

            break;
        }
        case 1: {
            v.Type = "http";
            break;
        }
        case 2: {
            v.Type = "oauth2";
            v.Flows = new map<@string, ж<OAuthFlow>>();
            ref var flow = ref heap<OAuthFlow>(new OAuthFlow(), out var Ꮡflow);
            flow.AuthorizationUrl = c.String(0) + "x"u8;
            v.Flows["implicit"] = Ꮡflow;
            flow.Scopes = new map<@string, @string>();
            flow.Scopes["foo"] = "bar";
            break;
        }
        case 3: {
            v.Type = "openIdConnect";
            v.OpenIdConnectUrl = "https://"u8 + c.String(0);
            break;
        }}

        v.Scheme = "basic";
    },
    [GoFunc("init.func7")] (ж<spec.Ref> v, randfill.Continue c) => {
        switch (c.Rand.Intn(7)) {
        case 0: {
            v.Value = spec.MustCreateRef("#/components/schemas/"u8 + randAlphanumString());
            break;
        }
        case 1: {
            v.Value = spec.MustCreateRef("#/components/responses/"u8 + randAlphanumString());
            break;
        }
        case 2: {
            v.Value = spec.MustCreateRef("#/components/headers/"u8 + randAlphanumString());
            break;
        }
        case 3: {
            v.Value = spec.MustCreateRef("#/components/securitySchemes/"u8 + randAlphanumString());
            break;
        }
        case 5: {
            v.Value = spec.MustCreateRef("#/components/parameters/"u8 + randAlphanumString());
            break;
        }
        case 6: {
            v.Value = spec.MustCreateRef("#/components/requestBodies/"u8 + randAlphanumString());
            break;
        }}

    },
    [GoFunc("init.func8")] (ж<Parameter> v, randfill.Continue c) => {
        if (c.Rand.Intn(refChance) == 0) {
            c.Fill(v.ᏑRefable);
            return;
        }
        c.Fill(v.ᏑParameterProps);
        c.Fill(v.ᏑVendorExtensible);

        switch (c.Rand.Intn(3)) {
        case 0: {
            v.In = "query";
            break;
        }
        case 1: {
            v.In = "header";
            break;
        }
        case 2: {
            v.In = "cookie";
            break;
        }}

    },
    [GoFunc("init.func9")] (ж<RequestBody> v, randfill.Continue c) => {
        if (c.Rand.Intn(refChance) == 0) {
            c.Fill(v.ᏑRefable);
            return;
        }
        c.Fill(v.ᏑRequestBodyProps);
        c.Fill(v.ᏑVendorExtensible);
    },
    [GoFunc("init.func10")] (ж<Header> v, randfill.Continue c) => {
        if (c.Rand.Intn(refChance) == 0) {
            c.Fill(v.ᏑRefable);
            return;
        }
        c.Fill(v.ᏑHeaderProps);
        c.Fill(v.ᏑVendorExtensible);
    },
    [GoFunc("init.func11")] (ж<ResponsesProps> v, randfill.Continue c) => {
        c.Fill(v.ᏑDefault);
        nint n = c.Rand.Intn(5);
        for (nint i = 0; i < n; i++) {
            ref var r2 = ref heap<Response>(new Response(), out var Ꮡr2);
            c.Fill(Ꮡr2);
            nint code = c.Rand.Intn(500) + 100;
            v.StatusCodeResponses = new map<nint, ж<Response>>();
            v.StatusCodeResponses[code] = Ꮡr2;
        }
    },
    [GoFunc("init.func12")] (ж<Response> v, randfill.Continue c) => {
        if (c.Rand.Intn(refChance) == 0) {
            c.Fill(v.ᏑRefable);
            return;
        }
        c.Fill(v.ᏑResponseProps);
        c.Fill(v.ᏑVendorExtensible);
    },
    [GoFunc("init.func13")] (ж<Operation> v, randfill.Continue c) => {
        c.FillNoCustom(v.OrTypedNil());
        foreach (var (i, val) in range(v.SecurityRequirement)) {
            if (val == nil) {
                v.SecurityRequirement[i] = new map<@string, slice<@string>>();
            }

            foreach (var (k, vΔ1) in val) {
                if (vΔ1 == nil) {
                    val[k] = new slice<@string>(0);
                }
            }
        }
    },
    [GoFunc("init.func14")] (ж<spec.Extensions> v, randfill.Continue c) => {
        nint numChildren = c.Rand.Intn(5);
        for (nint i = 0; i < numChildren; i++) {
            if (v.ValueSlot == nil) {
                v.ValueSlot = new spec.Extensions(new map<@string, any>{});
            }
            var evalᴛ3 = c.String(0);
            var evalᴛ4 = c.String(0);
            (v.ValueSlot)["x-"u8 + evalᴛ3] = evalᴛ4;
        }
    },
    [GoFunc("init.func15")] (ж<spec.ExternalDocumentation> v, randfill.Continue c) => {
        c.Fill(v.ᏑDescription);
        v.URL = "https://"u8 + randAlphanumString();
    },
    [GoFunc("init.func16")] (ж<spec.SchemaURL> v, randfill.Continue c) => {
        v.Value = (spec.SchemaURL)("https://"u8 + randAlphanumString());
    },
    [GoFunc("init.func17")] (ж<spec.SchemaOrBool> v, randfill.Continue c) => {
        v.Value = new spec.SchemaOrBool();

        if (c.Bool()) {
            v.Allows = c.Bool();
        } else {
            v.Schema = Ꮡ(new spec.Schema());
            v.Allows = true;
            c.Fill(v.ᏑSchema);
        }
    },
    [GoFunc("init.func18")] (ж<spec.SchemaOrArray> v, randfill.Continue c) => {
        v.Value = new spec.SchemaOrArray();
        if (c.Bool()) {
            ref var schema = ref heap<spec.Schema>(new spec.Schema(), out var Ꮡschema);
            c.Fill(Ꮡschema);
            v.Schema = Ꮡschema;
        } else {
            v.Schemas = [];
            nint numChildren = c.Rand.Intn(5);
            for (nint i = 0; i < numChildren; i++) {
                ref var schema = ref heap<spec.Schema>(new spec.Schema(), out var Ꮡschema);
                c.Fill(Ꮡschema);
                v.Schemas = append(v.Schemas, schema);
            }
        }
    },
    [GoFunc("init.func19")] (ж<spec.SchemaOrStringArray> v, randfill.Continue c) => {
        if (c.Bool()) {
            v.Value = new spec.SchemaOrStringArray();
            if (c.Bool()) {
                c.Fill(v.ᏑProperty);
            } else {
                c.Fill(v.ᏑSchema);
            }
        }
    },
    [GoFunc("init.func20")] (ж<spec.Schema> v, randfill.Continue c) => {
        if (c.Rand.Intn(refChance) == 0) {
            c.Fill(v.of(spec.Schema.ᏑRef));
            return;
        }
        if (c.Bool()) {
            c.Fill(v.of(spec.Schema.ᏑDefault));
            c.Fill(v.of(spec.Schema.ᏑDescription));
            c.Fill(v.of(spec.Schema.ᏑExample));
            c.Fill(v.of(spec.Schema.ᏑExternalDocs));

            c.Fill(v.of(spec.Schema.ᏑFormat));
            c.Fill(v.of(spec.Schema.ᏑReadOnly));
            c.Fill(v.of(spec.Schema.ᏑRequired));
            c.Fill(v.of(spec.Schema.ᏑTitle));
            v.Type = new spec.StringOrArray(new @string[]{"file"}.slice());
        } else {
            c.Fill(v.ᏑSchemaProps);
            c.Fill(v.ᏑSwaggerSchemaProps);
            c.Fill(v.ᏑVendorExtensible);
            c.Fill(v.ᏑExtraProps);
        }
    }
}.slice()); }
public static ref slice<any> OpenAPIV3FuzzFuncs => ref ((StaticBox<slice<any>>)ᏑOpenAPIV3FuzzFuncs).ValueSlot;

} // end spec3_package
