#!/usr/bin/env python3
"""
Hytale Mod Build Tool
A simple tool to package Hytale mods for distribution.
"""

import json
import os
import shutil
import zipfile
from pathlib import Path

def load_config():
    """Load the mod configuration from package.json"""
    with open('package.json', 'r') as f:
        return json.load(f)

def create_directory_structure(base_path):
    """Create the necessary directory structure for the build"""
    directories = [
        'assets/models',
        'assets/textures', 
        'assets/animations',
        'assets/sounds',
        'assets/particles',
        'assets/ui',
        'data/items',
        'data/blocks',
        'data/entities',
        'data/worldgen',
        'data/recipes',
        'data/loot_tables'
    ]
    
    for directory in directories:
        full_path = base_path / directory
        full_path.mkdir(parents=True, exist_ok=True)

def copy_assets(config, build_path):
    """Copy assets to the build directory"""
    assets = config.get('assets', {})
    
    for asset_type, source_path in assets.items():
        if os.path.exists(source_path):
            dest_path = build_path / 'assets' / asset_type
            if os.path.exists(dest_path):
                shutil.rmtree(dest_path)
            shutil.copytree(source_path, dest_path)
            print(f"Copied {asset_type} assets")

def copy_data(config, build_path):
    """Copy data files to the build directory"""
    data = config.get('data', {})
    
    for data_type, source_path in data.items():
        if os.path.exists(source_path):
            dest_path = build_path / 'data' / data_type
            if os.path.exists(dest_path):
                shutil.rmtree(dest_path)
            shutil.copytree(source_path, dest_path)
            print(f"Copied {data_type} data")

def create_mod_info(config, build_path):
    """Create mod.info file in the build directory"""
    mod_info = config.get('mod_info', {})
    
    with open(build_path / 'mod.info', 'w') as f:
        json.dump(mod_info, f, indent=2)
    
    print("Created mod.info file")

def package_mod(config, build_path):
    """Package the mod into a zip file"""
    mod_info = config.get('mod_info', {})
    mod_name = mod_info.get('id', 'mod')
    version = mod_info.get('version', '1.0.0')
    
    package_name = f"{mod_name}-v{version}.zip"
    package_path = Path('dist') / package_name
    
    # Create dist directory if it doesn't exist
    package_path.parent.mkdir(exist_ok=True)
    
    with zipfile.ZipFile(package_path, 'w', zipfile.ZIP_DEFLATED) as zipf:
        for root, dirs, files in os.walk(build_path):
            for file in files:
                file_path = Path(root) / file
                arcname = file_path.relative_to(build_path)
                zipf.write(file_path, arcname)
    
    print(f"Packaged mod: {package_name}")
    return package_path

def main():
    """Main build function"""
    print("Building Hytale Mod...")
    
    # Load configuration
    try:
        config = load_config()
    except FileNotFoundError:
        print("Error: package.json not found!")
        return
    
    # Create build directory
    build_path = Path('build/temp')
    if build_path.exists():
        shutil.rmtree(build_path)
    build_path.mkdir(parents=True)
    
    # Create directory structure
    create_directory_structure(build_path)
    
    # Copy assets and data
    copy_assets(config, build_path)
    copy_data(config, build_path)
    
    # Create mod.info file
    create_mod_info(config, build_path)
    
    # Package the mod
    package_path = package_mod(config, build_path)
    
    # Clean up temporary build directory
    shutil.rmtree(build_path)
    
    print("Build completed successfully!")

if __name__ == "__main__":
    main()
