namespace go.github.com.emicklei.go_restful.v3;

using http = go.net.http_package;
using go.net;

partial class restful_package {

partial interface RouteSelector {
    (ж<WebService> selectedService, ж<Route> selected, error err) SelectRoute(slice<ж<WebService>> webServices, ж<http.Request> httpRequest);
}

} // end restful_package
