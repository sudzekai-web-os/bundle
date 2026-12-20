global using HttpMethodPolicy = Sudzekai.LinCtrl.Abi.Descriptor<Sudzekai.LinCtrl.Abi.Primitives.StringView>;
global using HttpRateLimitingPolicy = Sudzekai.LinCtrl.Abi.Descriptor<Sudzekai.LinCtrl.Abi.Primitives.StringView>;
global using HttpRoutePolicy = Sudzekai.LinCtrl.Abi.Descriptor<Sudzekai.LinCtrl.Abi.Primitives.StringView>;
global using AuthorizationPolicy = Sudzekai.LinCtrl.Abi.Descriptor<Sudzekai.LinCtrl.Abi.Collections.ArrayView<Sudzekai.LinCtrl.Abi.Primitives.StringView>>;
global using HttpRequestHandleDelegate = Sudzekai.LinCtrl.Abi.Delegates.AsyncBinaryDelegateDescriptor<Sudzekai.LinCtrl.Http.Abi.HttpRequestDescriptor, Sudzekai.LinCtrl.Http.Abi.HttpResponseDescriptor>;