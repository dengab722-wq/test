# Data Directory

This directory contains data assets and configuration files for your Hytale mod.

## File Types
- `items/` - Item definitions and properties
- `blocks/` - Block definitions and behaviors
- `entities/` - Entity configurations
- `worldgen/` - World generation settings
- `recipes/` - Crafting recipes
- `loot_tables/` - Loot table configurations

## Configuration Format
Most data files use JSON format. Example structure:

```json
{
  "mod_id": "mymod",
  "version": "1.0.0",
  "items": {
    "example_item": {
      "display_name": "Example Item",
      "texture": "mymod:textures/example_item.png",
      "properties": {
        "stack_size": 64,
        "rarity": "common"
      }
    }
  }
}
```

## Best Practices
- Use descriptive names for your data files
- Include mod ID prefixes to avoid conflicts
- Validate JSON syntax before testing
