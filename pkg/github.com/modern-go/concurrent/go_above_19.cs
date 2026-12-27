namespace go.github.com.modern_go;

using sync = sync_package;

partial class concurrent_package {

partial struct Map {
    /*embed*/ public sync_package.Map ΔMap;
}

public static ж<Map> NewMap() {
    return Ꮡ(new Map());
}

} // end concurrent_package
