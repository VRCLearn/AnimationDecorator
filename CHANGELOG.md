# Changelog

The format follows [Keep a Changelog](https://keepachangelog.com/en/1.1.0/). Versions follow [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## [Unreleased]

### Changed

- Update installed copies of HierarchyDecorator and ProjectDecorator together with this package to share palette edits and Undo history.
- Distinguish state label abbreviations from keyboard shortcuts in preferences.

### Fixed

- Only handle layer shortcuts in the focused Animator with the exact platform modifiers. Leave modified F2, Copy, Paste and Duplicate shortcuts to Unity.
- Undo a node color and its shared recent color together. Keep other node colors when undoing after closing an additive scene.
- Keep later shared swatches, icons and selections when undoing a change after closing an additive scene.
- Protect the shared palette against corrupt files, external changes and interrupted writes. Keep editing in memory and warn once if it cannot be saved.
- Undo and redo preference changes and resets independently of other edits. Restored preferences are saved to disk.

## [1.0.0] - 2026-12-16

### Added

- Add a UnityDecorator node palette with hover previews, shared swatches and reset.
- Add layer shortcuts, layer and parameter scrolling, default layer weight and compatible condition mode preservation.
- Add two-line state and motion labels, dimmed inactive indicators and Alt reveal.
- Enable the custom grid by default and add major and minor grid controls, Ctrl-inverted snapping, canvas, text and selection colors and category and individual node colors.
- Show optional type labels and full-name tooltips in the Animator Parameters tab.
- Declare VRCIcons 1.0.0 or later as a VPM dependency. UPM installation remains independent.
- Initialize AnimationDecorator as a standalone editor package.
- Add the AnimationDecorator preferences page and menu entry, shared language selection and UnityDecorator home.

[Unreleased]: https://github.com/VRCLearn/AnimationDecorator/compare/1.0.0...HEAD
[1.0.0]: https://github.com/VRCLearn/AnimationDecorator/releases/tag/1.0.0
