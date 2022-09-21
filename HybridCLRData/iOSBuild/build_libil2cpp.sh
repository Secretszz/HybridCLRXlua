#!/bin/bash
export CMAKE_ROOT=/Applications/CMake.app/Contents/bin
export PATH=$CMAKE_ROOT:$PATH

export HUATUO_IL2CPP_SOURCE_DIR=$(pushd ../LocalIl2CppData/il2cpp > /dev/null && pwd && popd > /dev/null)
export IPHONESIMULATOR_VERSION=

rm -rf build

mkdir build
cd build
cmake ..
make -j16

if [ -f "libil2cpp.a" ]
then
	echo 'build libil2cpp succ'
else
    echo "build libil2cpp fail"
    exit 1
fi
