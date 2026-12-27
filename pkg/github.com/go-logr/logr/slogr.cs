/*
Copyright 2023 The logr Authors.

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
using slog = log.slog_package;
using log;

partial class logr_package {

public static Logger FromSlogHandler(slog.Handler handler) {
    var (handlerΔ1, ok) = handler._<ж<slogHandler>>(ᐧ); if (ok) {
        if (handlerΔ1.sink == nil) {
            return Discard();
        }
        return New(handlerΔ1.sink).V((nint)handlerΔ1.levelBias);
    }
    return New(new slogSinkжLogSink(Ꮡ(new slogSink(handler: handler))));
}

public static slog.Handler ToSlogHandler(Logger logger) {
    {
        var (sink, ok) = logger.GetSink()._<ж<slogSink>>(ᐧ); if (ok && logger.GetV() == 0) {
            return sink.handler;
        }
    }

    var handler = Ꮡ(new slogHandler(sink: logger.GetSink(), levelBias: ((slog.Level)logger.GetV())));
    {
        var (slogSink, ok) = handler.sink._<SlogSink>(ᐧ); if (ok) {
            handler.slogSink = slogSink;
        }
    }
    return new slogHandlerжHandler(handler);
}

partial interface SlogSink :
    LogSink
{
    error Handle(context.Context ctx, slog.Record record);
    SlogSink WithAttrs(slice<slog.Attr> attrs);
    SlogSink WithGroup(@string name);
}

} // end logr_package
