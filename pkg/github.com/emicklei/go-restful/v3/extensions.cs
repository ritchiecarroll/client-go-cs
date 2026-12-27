namespace go.github.com.emicklei.go_restful.v3;

partial class restful_package {

partial struct ExtensionProperties {
    public map<@string, any> Extensions;
}

internal static void AddExtension⁔(/*this*/ ref ExtensionProperties ep, @string key, any value) {
    if (ep.Extensions == nil) {
        ep.Extensions = new map<@string, any>{[key] = value};
    } else {
        ep.Extensions[key] = value;
    }
}

} // end restful_package
