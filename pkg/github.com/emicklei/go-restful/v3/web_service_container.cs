namespace go.github.com.emicklei.go_restful.v3;

using http = go.net.http_package;
using go.net;

partial class restful_package {

public static ж<Container> DefaultContainer;

internal static void initΔ3() {
    DefaultContainer = NewContainer();
    DefaultContainer.ServeMux = http.DefaultServeMux;
}

public static readonly ж<bool> ᏑDoNotRecover = new StaticBox<bool>(false);
public static ref bool DoNotRecover => ref ((StaticBox<bool>)ᏑDoNotRecover).ValueSlot;

public static void Add(ж<WebService> service) {
    DefaultContainer.Add(service);
}

public static void Filter(FilterFunction filter) {
    DefaultContainer.Filter(filter);
}

public static slice<ж<WebService>> RegisteredWebServices() {
    return DefaultContainer.RegisteredWebServices();
}

} // end restful_package
