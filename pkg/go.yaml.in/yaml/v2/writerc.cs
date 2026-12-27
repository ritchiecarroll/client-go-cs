namespace go.go.yaml.@in.yaml.v2;

partial class yaml_package {

internal static bool yaml_emitter_set_writer_error(ref yaml_emitter_t emitter, @string problem) {
    emitter.error = yaml_WRITER_ERROR;
    emitter.problem = problem;
    return false;
}

internal static partial bool yaml_emitter_flush(ж<yaml_emitter_t> Ꮡemitter) {
    ref var emitter = ref Ꮡemitter.DerefOrNull();

    if (emitter.write_handler == nil) {
        throw panic("write handler not set");
    }

    if (emitter.buffer_pos == 0) {
        return true;
    }

    var err = emitter.write_handler(Ꮡemitter, emitter.buffer.slice(0, emitter.buffer_pos)); if (err != nil) {
        return yaml_emitter_set_writer_error(ref (Ꮡemitter).DerefOrNull(), "write error: "u8 + err.Error());
    }
    emitter.buffer_pos = 0;
    return true;
}

} // end yaml_package
