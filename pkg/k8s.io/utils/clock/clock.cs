/*
Copyright 2014 The Kubernetes Authors.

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

namespace go.k8s.io.utils;

using time = time_package;

partial class clock_package {

partial interface PassiveClock {
    time.Time Now();
    time.Duration Since(time.Time _);
}

partial interface Clock :
    PassiveClock
{
    /*<-*/channel<time.Time> After(time.Duration d);
    Timer NewTimer(time.Duration d);
    void Sleep(time.Duration d);
    /*<-*/channel<time.Time> Tick(time.Duration d);
}

partial interface WithTicker :
    Clock
{
    Ticker NewTicker(time.Duration _);
}

partial interface WithDelayedExecution :
    Clock
{
    Timer AfterFunc(time.Duration d, Action f);
}

partial interface WithTickerAndDelayedExecution :
    WithTicker
{
    Timer AfterFunc(time.Duration d, Action f);
}

partial interface Ticker {
    /*<-*/channel<time.Time> C();
    void Stop();
}

internal static WithTicker _ᴛ1ʗ = ((WithTicker)new RealClock());

partial struct RealClock {
}

internal static time.Time Now⁔(/*this*/ RealClock _) {
    return time.Now();
}

internal static time.Duration Since⁔(/*this*/ RealClock _, time.Time ts) {
    return time.Since(ts);
}

internal static /*<-*/channel<time.Time> After⁔(/*this*/ RealClock _, time.Duration d) {
    return time.After(d);
}

internal static Timer NewTimer⁔(/*this*/ RealClock _, time.Duration d) {
    return new realTimerжTimer(Ꮡ(new realTimer(
        timer: time.NewTimer(d)
    )));
}

internal static Timer AfterFunc⁔(/*this*/ RealClock _, time.Duration d, Action f) {
    return new realTimerжTimer(Ꮡ(new realTimer(
        timer: time.AfterFunc(d, f)
    )));
}

internal static /*<-*/channel<time.Time> Tick⁔(/*this*/ RealClock _, time.Duration d) {
    return time.Tick(d);
}

internal static Ticker NewTicker⁔(/*this*/ RealClock _, time.Duration d) {
    return new realTickerжTicker(Ꮡ(new realTicker(
        ticker: time.NewTicker(d)
    )));
}

internal static void Sleep⁔(/*this*/ RealClock _, time.Duration d) {
    time.Sleep(d);
}

partial interface Timer {
    /*<-*/channel<time.Time> C();
    bool Stop();
    bool Reset(time.Duration d);
}

internal static Timer _ᴛ2ʗ = ((Timer)new realTimerжTimer(Ꮡ(new realTimer())));

partial struct realTimer {
    internal ж<time.Timer> timer;
}

internal static /*<-*/channel<time.Time> C⁔(/*this*/ ref realTimer r) {
    return r.timer.C;
}

internal static bool Stop⁔(/*this*/ ref realTimer r) {
    return r.timer.Stop();
}

internal static bool Reset⁔(/*this*/ ref realTimer r, time.Duration d) {
    return r.timer.Reset(d);
}

partial struct realTicker {
    internal ж<time.Ticker> ticker;
}

internal static /*<-*/channel<time.Time> C⁔(/*this*/ ref realTicker r) {
    return r.ticker.C;
}

internal static void Stop⁔(/*this*/ ref realTicker r) {
    r.ticker.Stop();
}

} // end clock_package
