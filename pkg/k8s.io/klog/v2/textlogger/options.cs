/*
Copyright 2021 The Kubernetes Authors.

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

namespace go.k8s.io.klog.v2;

using flag = flag_package;
using io = io_package;
using os = os_package;
using strconv = strconv_package;
using time = time_package;
using verbosity = go.k8s.io.klog.v2.@internal.verbosity_package;
using go.k8s.io.klog.v2.@internal;
using ꓸꓸꓸConfigOption = variadic<textlogger_package.ConfigOption>;

partial class textlogger_package {

partial struct Config {
    internal ж<verbosity.VState> vstate;
    internal configOptions co;
}

internal static flag.Value Verbosity⁔(/*this*/ ref Config c) {
    return c.vstate.V();
}

internal static flag.Value VModule⁔(/*this*/ ref Config c) {
    return c.vstate.VModule();
}

public delegate void ConfigOption(ж<configOptions> co);

public partial struct configOptions {
    internal @string verbosityFlagName;
    internal @string vmoduleFlagName;
    internal nint verbosityDefault;
    internal ж<time.Time> fixedTime;
    internal Func<nint, (@string, nint)> unwind;
    internal bool withHeader;
    internal io.Writer output;
}

public static ConfigOption VerbosityFlagName(@string name) {
    return [GoFunc("VerbosityFlagName.func1")] (ж<configOptions> co) => {
        co.verbosityFlagName = name;
    };
}

public static ConfigOption VModuleFlagName(@string name) {
    return [GoFunc("VModuleFlagName.func1")] (ж<configOptions> co) => {
        co.vmoduleFlagName = name;
    };
}

public static ConfigOption Verbosity(nint level) {
    return [GoFunc("Verbosity.func1")] (ж<configOptions> co) => {
        co.verbosityDefault = level;
    };
}

public static ConfigOption Output(io.Writer output) {
    return [GoFunc("Output.func1")] (ж<configOptions> co) => {
        co.output = output;
    };
}

public static ConfigOption FixedTime(time.Time tsʗp) {
    ref var ts = ref heap(tsʗp, out var Ꮡts);

    return [GoFunc("FixedTime.func1")] (ж<configOptions> co) => {
        co.fixedTime = Ꮡts;
    };
}

public static ConfigOption WithHeader(bool enabled) {
    return [GoFunc("WithHeader.func1")] (ж<configOptions> co) => {
        co.withHeader = enabled;
    };
}

public static ConfigOption Backtrace(Func<nint, (@string, nint)> unwind) {
    return [GoFunc("Backtrace.func1")] (ж<configOptions> co) => {
        co.unwind = unwind;
    };
}

public static ж<Config> NewConfig(params ꓸꓸꓸConfigOption optsʗp) {
    var opts = optsʗp.sslice();

    var c = Ꮡ(new Config(
        vstate: verbosity.New(),
        co: new configOptions(
            verbosityFlagName: "v",
            vmoduleFlagName: "vmodule",
            verbosityDefault: 0,
            unwind: runtimeBacktrace,
            withHeader: true,
            output: new os.FileжWriter(os.Stderr)
        )
    ));
    foreach (var (_, opt) in range(opts)) {
        opt(c.Ꮡco);
    }

    _ = c.Verbosity().Set(strconv.FormatInt((int64)c.co.verbosityDefault, 10));
    return c;
}

internal static void AddFlags⁔(/*this*/ ref Config c, ж<flag.FlagSet> Ꮡfs) {
    ref var fs = ref Ꮡfs.DerefOrNull();

    fs.Var(c.Verbosity(), c.co.verbosityFlagName, "number for the log level verbosity of the testing logger");
    fs.Var(c.VModule(), c.co.vmoduleFlagName, "comma-separated list of pattern=N log level settings for files matching the patterns");
}

} // end textlogger_package
