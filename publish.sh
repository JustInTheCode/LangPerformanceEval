#!/bin/bash

publish_dotnet_app() {
    local project_path="$1"
    local old_name="$2"
    local new_name="$3"
    shift 3
    local publish_args=("$@")

    echo "Publishing $new_name..."

    local output_dir="./publish_output"
    if [ -d "$output_dir" ]; then
        rm -rf "$output_dir"
    fi

    dotnet publish "$project_path" -c Release -r linux-x64 "${publish_args[@]}" --output "$output_dir" --nologo

    if [ -f "$output_dir/$old_name" ]; then
        mv "$output_dir/$old_name" "./$new_name"
        chmod +x "./$new_name"
        echo "Successfully published $new_name!"
    else
        echo "Error: Expected binary $old_name not found in $output_dir!"
    fi
}

publish_go_app() {
    local project_path="$1"
    local output_name="$2"

    echo "Publishing $output_name..."

    if [ -f "$output_name" ]; then
        rm -f "$output_name"
    fi

    if [ ! -d "$project_path" ]; then
        echo "Error: Go project path $project_path does not exist!"
        return 1
    fi

    pushd "$project_path" > /dev/null
    go build -o "../$output_name" .
    popd > /dev/null

    if [ -f "$output_name" ]; then
        chmod +x "$output_name"
        echo "Successfully published $output_name!"
    else
        echo "Error: Go binary $output_name not found!"
    fi
}

publish_rust_app() {
    local project_path="$1"
    local binary_name="$2"
    local output_name="$3"

    echo "Publishing $output_name..."

    if [ -f "$output_name" ]; then
        rm -f "$output_name"
    fi

    if [ ! -d "$project_path" ]; then
        echo "Error: Rust project path $project_path does not exist!"
        return 1
    fi

    pushd "$project_path" > /dev/null
    cargo build --release
    cp ./target/release/$binary_name ../$output_name
    popd > /dev/null

    if [ -f "$output_name" ]; then
        chmod +x "$output_name"
        echo "Successfully published $output_name!"
    else
        echo "Error: Rust binary $output_name not found!"
    fi
}

publish_dotnet_app "./DotNetWorkload" "DotNetWorkload" "DotNetWorkloadJitApp" "--self-contained" "true" "/p:PublishSingleFile=true"
publish_dotnet_app "./DotNetLight" "DotNetLight" "DotNetLightJitApp" "--self-contained" "true" "/p:PublishSingleFile=true"
publish_dotnet_app "./DotNetWorkload" "DotNetWorkload" "DotNetWorkloadAotApp" "/p:PublishAot=true"
publish_dotnet_app "./DotNetLight" "DotNetLight" "DotNetLightAotApp" "/p:PublishAot=true"

publish_go_app "./GolangWorkload" "GolangWorkloadApp"
publish_go_app "./GolangLight" "GolangLightApp"

publish_rust_app "./RustWorkload" "RustWorkload" "RustWorkloadApp"
publish_rust_app "./RustLight" "RustLight" "RustLightApp"

publish_dotnet_app "./PerformanceProfiler" "PerformanceProfiler" "PerformanceProfilerApp" "--self-contained" "true" "/p:PublishSingleFile=true"

echo "All builds completed successfully!"
