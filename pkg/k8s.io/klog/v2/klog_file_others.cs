namespace go.k8s.io.klog.v2;

using user = go.os.user_package;
using go.os;

partial class klog_package {

internal static @string getUserName() {
    ᏑuserNameOnce.Do([GoFunc("getUserName.func1")] () => {
        var (current, err) = user.Current();
        if (err == nil) {
            userName = current.Username;
        }
    });

    return userName;
}

} // end klog_package
