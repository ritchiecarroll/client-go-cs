namespace go.github.com.modern_go;

using os = os_package;
using log = log_package;
using ioutil = io.ioutil_package;
using io;
using io = io_package;

partial class concurrent_package {

public static ж<log.Logger> ErrorLogger = log.New(new os.FileжWriter(os.Stderr), "", 0);

public static ж<log.Logger> InfoLogger = log.New(ioutil.Discard, "", 0);

} // end concurrent_package
