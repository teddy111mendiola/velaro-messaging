pushd server\Velaro.Messaging
start /B dotnet watch run
popd

pushd client
start /B yarn dev
popd

pushd messenger
start /B yarn dev
popd

mkdir c:\velaro\azurite
start /B azurite -s -l c:\velaro\azurite -d c:\velaro\azurite\debug.log
