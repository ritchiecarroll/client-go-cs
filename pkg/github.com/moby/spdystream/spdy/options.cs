namespace go.github.com.moby.spdystream;

partial class spdy_package {

public delegate void FramerOption(ж<Framer> _);

public static FramerOption WithMaxControlFramePayloadSize(uint32 size) {
    return [GoFunc("WithMaxControlFramePayloadSize.func1")] (ж<Framer> f) => {
        f.maxFrameLength = size;
    };
}

public static FramerOption WithMaxHeaderFieldSize(uint32 size) {
    return [GoFunc("WithMaxHeaderFieldSize.func1")] (ж<Framer> f) => {
        f.maxHeaderFieldSize = size;
    };
}

public static FramerOption WithMaxHeaderCount(uint32 count) {
    return [GoFunc("WithMaxHeaderCount.func1")] (ж<Framer> f) => {
        f.maxHeaderCount = count;
    };
}

} // end spdy_package
