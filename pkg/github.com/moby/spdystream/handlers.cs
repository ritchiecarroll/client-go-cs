/*
   Copyright 2014-2021 Docker Inc.

   Licensed under the Apache License, Version 2.0 (the "License");
   you may not use this file except in compliance with the License.
   You may obtain a copy of the License at

       http://www.apache.org/licenses/LICENSE-2.0

   Unless required by applicable law or agreed to in writing, software
   distributed under the License is distributed on an "AS IS" BASIS,
   WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either express or implied.
   See the License for the specific language governing permissions and
   limitations under the License.
*/

namespace go.github.com.moby;

using io = io_package;
using http = go.net.http_package;
using go.net;

partial class spdystream_package {

public static partial void MirrorStreamHandler(ж<Stream> stream) {
    var replyErr = stream.SendReply(new http.Header(new map<@string, slice<@string>>{}), false);
    if (replyErr != nil) {
        return;
    }

    goǃ([GoFunc("MirrorStreamHandler.func1")] () => {
        io.Copy(new StreamжWriter(stream), new StreamжReader(stream));
        stream.Close();
    });
    goǃ([GoFunc("MirrorStreamHandler.func2")] () => {
        for (;;) {
            var (header, receiveErr) = stream.Value.ReceiveHeader();
            if (receiveErr != nil) {
                return;
            }
            var sendErr = stream.SendHeader(header, false);
            if (sendErr != nil) {
                return;
            }
        }
    });
}

public static void NoOpStreamHandler(ж<Stream> stream) {
    stream.SendReply(new http.Header(new map<@string, slice<@string>>{}), false);
}

} // end spdystream_package
