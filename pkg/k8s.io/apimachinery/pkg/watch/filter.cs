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

namespace go.k8s.io.apimachinery.pkg;

using sync = sync_package;

partial class watch_package {

public delegate (Event @out, bool keep) FilterFunc(Event @in);

public static partial Interface Filter(Interface w, FilterFunc f) {
    var fw = Ꮡ(new filteredWatch(
        incoming: w,
        result: new channel<Event>(0),
        f: f
    ));
    var fwʗ1 = fw;
    goǃ(fwʗ1.loop);
    return new filteredWatchжInterface(fw);
}

partial struct filteredWatch {
    internal Interface incoming;
    internal channel<Event> result;
    internal FilterFunc f;
}

internal static /*<-*/channel<Event> ResultChan⁔(/*this*/ ref filteredWatch fw) {
    return fw.result.AsRecvOnly();
}

internal static partial void Stop⁔(/*this*/ ref filteredWatch fw) {
    fw.incoming.Stop();
}

internal static void loop⁔(/*this*/ ж<filteredWatch> Ꮡfw) { GoFrame ᒐ = default; try {
    ref var fw = ref Ꮡfw.DerefOrNull();

    defer(ᴛ1 => close(ᴛ1), Ꮡfw.Value.result, ref ᒐ);
    foreach (var @event in fw.incoming.ResultChan()) {
        var (filtered, keep) = fw.f(@event);
        if (keep) {
            fw.result.ᐸꟷ(filtered);
        }
    }
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); } finally { ᒐ.Run(); } }

partial struct Recorder {
    /*embed*/ public Interface Interface;
    internal sync.Mutex @lock;
    internal slice<Event> events;
}

internal static Interface _ᴛ1ʗ = new RecorderжInterface(Ꮡ(new Recorder()));

public static ж<Recorder> NewRecorder(Interface w) {
    var r = Ꮡ(new Recorder());
    r.Interface = Filter(w, new FilterFunc(r.record));
    return r;
}

internal static (Event, bool) record⁔(/*this*/ ж<Recorder> Ꮡr, Event @in) { GoFrame ᒐ = default; bool ᒐd1 = false; try {
    ref var r = ref Ꮡr.DerefOrNull();

    r.@lock.Lock();
    /* defer r.lock.Unlock() */ ᒐd1 = true;
    r.events = append(r.events, @in);
    return (@in, true);
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { if (ᒐd1) Ꮡr.DerefOrNull().@lock.Unlock(); ᒐ.Run(); } }

internal static slice<Event> Events⁔(/*this*/ ж<Recorder> Ꮡr) { GoFrame ᒐ = default; bool ᒐd1 = false; try {
    ref var r = ref Ꮡr.DerefOrNull();

    r.@lock.Lock();
    /* defer r.lock.Unlock() */ ᒐd1 = true;
    var copied = new slice<Event>(len(r.events));
    copy(copied, r.events);
    return copied;
} catch (Exception ᒐe) when (ᒐ.Is(ᒐe)) { ᒐ.Capture(); return default; } finally { if (ᒐd1) Ꮡr.DerefOrNull().@lock.Unlock(); ᒐ.Run(); } }

} // end watch_package
