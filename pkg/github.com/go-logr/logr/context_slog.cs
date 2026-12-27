/*
Copyright 2019 The logr Authors.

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

namespace go.github.com.go_logr;

using context = context_package;
using fmt = fmt_package;
using slog = log.slog_package;
using log;

partial class logr_package {

public static (Logger, error) FromContext(context.Context ctx) {
    var v = ctx.Value(new contextKey());
    if (v == nil) {
        return (new Logger(), new notFoundError());
    }

    switch (v.type()) {
    case Logger vΔ1: {
        return (vΔ1, default);
    }
    case ж<slog.Logger> vΔ1: {
        return (FromSlogHandler(vΔ1.Handler()), default);
    }
    default: {
        var vΔ1 = v;
        throw panic(fmt.Sprintf("unexpected value type for logr context key: %T"u8, vΔ1));
        break;
    }}
}

public static ж<slog.Logger> FromContextAsSlogLogger(context.Context ctx) {
    var v = ctx.Value(new contextKey());
    if (v == nil) {
        return default;
    }

    switch (v.type()) {
    case Logger vΔ1: {
        return slog.New(ToSlogHandler(vΔ1));
    }
    case ж<slog.Logger> vΔ1: {
        return vΔ1;
    }
    default: {
        var vΔ1 = v;
        throw panic(fmt.Sprintf("unexpected value type for logr context key: %T"u8, vΔ1));
        break;
    }}
}

public static Logger FromContextOrDiscard(context.Context ctx) {
    var (logger, err) = FromContext(ctx); if (err == nil) {
        return logger;
    }
    return Discard();
}

public static context.Context NewContext(context.Context ctx, Logger logger) {
    return context.WithValue(ctx, new contextKey(), logger);
}

public static context.Context NewContextWithSlogLogger(context.Context ctx, ж<slog.Logger> logger) {
    return context.WithValue(ctx, new contextKey(), logger.OrTypedNil());
}

} // end logr_package
