# Asset Creation Guide

This guide covers how to create assets for your Hytale mod using the available tools.

## Required Tools

### 1. Blockbench
- Download from [blockbench.net](https://blockbench.net/)
- Install the Hytale plugin when available
- Used for creating models, textures, and animations

### 2. Hytale Asset Editor
- Official tool from Hytale team
- Used for configuring game assets
- Supports most asset types

### 3. Asset Graph Editor
- Internal tool being released to the public
- Used for complex systems like world generation and NPCs

## Model Creation

### Using Blockbench
1. **Setup**:
   - Install Blockbench
   - Install Hytale plugin (when available)
   - Create new project with Hytale settings

2. **Modeling**:
   - Use cube modeling for block-style models
   - Keep poly count reasonable for performance
   - Follow Hytale's art style

3. **Texturing**:
   - Create 16x16 or 32x32 textures for blocks
   - Use higher resolution for items and entities
   - Follow Hytale's color palette

4. **Export**:
   - Export as .hmodel format
   - Place in `assets/models/` directory

### Model Guidelines
- **Blocks**: Simple cube-based models
- **Items**: Hand-held models with proper scaling
- **Entities**: More complex models with animation support
- **Particles**: Simple geometric shapes

## Texture Creation

### Texture Standards
- **Blocks**: 16x16 or 32x32 pixels
- **Items**: 32x32 or 64x64 pixels
- **Entities**: 64x64 or 128x128 pixels
- **UI**: Various sizes depending on use case

### Best Practices
- Use consistent art style
- Create texture atlases when possible
- Include normal maps for 3D models
- Test textures in-game

## Animation

### Animation Types
- **Idle animations**: For entities and objects
- **Walk/run cycles**: For moving entities
- **Attack animations**: For combat
- **Interaction animations**: For usable objects

### Animation Guidelines
- Keep animations smooth and natural
- Use appropriate frame rates (15-30 FPS)
- Test animations in context
- Consider performance impact

## Sound Design

### Audio Formats
- **Effects**: .ogg or .wav files
- **Music**: .ogg files for looping
- **Voice**: .wav files for dialogue

### Sound Guidelines
- Keep file sizes reasonable
- Use appropriate compression
- Test sounds in-game
- Consider volume balance

## File Organization

### Directory Structure
```
assets/
├── models/
│   ├── blocks/
│   ├── items/
│   ├── entities/
│   └── particles/
├── textures/
│   ├── blocks/
│   ├── items/
│   ├── entities/
│   └── ui/
├── animations/
│   ├── entities/
│   └── objects/
├── sounds/
│   ├── effects/
│   ├── music/
│   └── voice/
└── particles/
    └── effects/
```

### Naming Conventions
- Use lowercase with underscores
- Include mod prefix: `mymod_item_name`
- Be descriptive but concise
- Avoid special characters

## Testing Assets

### In-Game Testing
1. Load assets in development environment
2. Test models and textures
3. Verify animations play correctly
4. Check sound levels and quality
5. Test performance impact

### Common Issues
- Models not appearing: Check file paths and formats
- Textures missing: Verify texture paths and file names
- Animations not playing: Check animation configuration
- Sounds not playing: Verify audio format and paths

## Optimization

### Performance Tips
- Use efficient models with reasonable poly counts
- Compress textures without losing quality
- Optimize audio file sizes
- Test performance on different systems

### Asset Optimization Tools
- Texture compression tools
- Model optimization software
- Audio compression utilities
- Performance profiling tools

## Resources

### Official Documentation
- Hytale Asset Editor documentation
- Blockbench tutorials
- Hytale modding guides

### Community Resources
- Hytale modding Discord
- Community asset libraries
- Tutorial videos and guides

### Learning Materials
- 3D modeling tutorials
- Texture creation guides
- Sound design resources
- Game art principles
