namespace go.github.com.json_iterator.go;

using io = io_package;

partial class jsoniter_package {

partial interface IteratorPool {
    ж<Iterator> BorrowIterator(slice<byte> data);
    void ReturnIterator(ж<Iterator> iter);
}

partial interface StreamPool {
    ж<Stream> BorrowStream(io.Writer writer);
    void ReturnStream(ж<Stream> stream);
}

internal static ж<Stream> BorrowStream⁔(/*this*/ ref frozenConfig cfg, io.Writer writer) {
    var stream = cfg.streamPool.Get()._<ж<Stream>>();
    stream.Reset(writer);
    return stream;
}

internal static void ReturnStream⁔(/*this*/ ref frozenConfig cfg, ж<Stream> Ꮡstream) {
    ref var stream = ref Ꮡstream.DerefOrNull();

    stream.@out = default;
    stream.Error = default;
    stream.Attachment = default;
    cfg.streamPool.Put(Ꮡstream.OrTypedNil());
}

internal static ж<Iterator> BorrowIterator⁔(/*this*/ ref frozenConfig cfg, slice<byte> data) {
    var iter = cfg.iteratorPool.Get()._<ж<Iterator>>();
    iter.ResetBytes(data);
    return iter;
}

internal static void ReturnIterator⁔(/*this*/ ref frozenConfig cfg, ж<Iterator> Ꮡiter) {
    ref var iter = ref Ꮡiter.DerefOrNull();

    iter.Error = default;
    iter.Attachment = default;
    cfg.iteratorPool.Put(Ꮡiter.OrTypedNil());
}

} // end jsoniter_package
