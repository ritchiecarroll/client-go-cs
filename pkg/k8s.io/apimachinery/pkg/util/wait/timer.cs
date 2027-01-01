/*
Copyright 2023 The Kubernetes Authors.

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

namespace go.k8s.io.apimachinery.pkg.util;

using time = time_package;
using clock = go.k8s.io.utils.clock_package;
using go.k8s.io.utils;

partial class wait_package {

partial interface Timer :
    clock.Ticker
{
    void Next();
}

partial struct noopTimer {
    internal /*<-*/channel<time.Time> closedCh = /*<-*/channel<time.Time>.RecvOnly;
}

internal static noopTimer newNoopTimer() {
    var ch = new channel<time.Time>(0);
    close(ch);
    return new noopTimer(closedCh: ch.AsRecvOnly());
}

internal static /*<-*/channel<time.Time> C⁔(/*this*/ noopTimer t) {
    return t.closedCh;
}
internal static void Next⁔(/*this*/ noopTimer _) { }
internal static void Stop⁔(/*this*/ noopTimer _) { }

partial struct variableTimer {
    internal DelayFunc fn;
    internal clock.Timer t;
    internal Func<time.Duration, clock.Timer> @new;
}

internal static partial /*<-*/channel<time.Time> C⁔(/*this*/ ref variableTimer t) {
    if (t.t == nil) {
        var d = t.fn();
        t.t = t.@new(d);
    }
    return t.t.C();
}
internal static partial void Next⁔(/*this*/ ref variableTimer t) {
    if (t.t == nil) {
        return;
    }
    var d = t.fn();
    t.t.Reset(d);
}
internal static partial void Stop⁔(/*this*/ ref variableTimer t) {
    if (t.t == nil) {
        return;
    }
    t.t.Stop();
    t.t = default;
}

partial struct fixedTimer {
    internal time.Duration interval;
    internal clock.Ticker t;
    internal Func<time.Duration, clock.Ticker> @new;
}

internal static partial /*<-*/channel<time.Time> C⁔(/*this*/ ref fixedTimer t) {
    if (t.t == nil) {
        t.t = t.@new(t.interval);
    }
    return t.t.C();
}
internal static void Next⁔(/*this*/ ref fixedTimer t) {
}
internal static partial void Stop⁔(/*this*/ ref fixedTimer t) {
    if (t.t == nil) {
        return;
    }
    t.t.Stop();
    t.t = default;
}

public static readonly ж<Func<time.Duration, clock.Timer>> ᏑRealTimer = new StaticBox<Func<time.Duration, clock.Timer>>(default(Func<time.Duration, clock.Timer>));
public static ref Func<time.Duration, clock.Timer> RealTimer => ref ((StaticBox<Func<time.Duration, clock.Timer>>)ᏑRealTimer).ValueSlot;
internal static void initᴛRealTimer() { RealTimer = [GoWrapper("RealClock.NewTimer-fm", "k8s.io/utils/clock")] (time.Duration p1) => new clock.RealClock().NewTimer(p1); }

internal static clock.RealClock internalClock = new clock.RealClock();

} // end wait_package
