# Blockout Cube

Install the package by copying the `com.rren.blockout-cube` folder into a Unity project's `Packages` folder, or use **Package Manager → Install package from disk** and select its `package.json`.

1. Create a 1 m cube from **GameObject → 3D Object → Blockout Cube**.
2. Select the root and click **Resize Faces** in the Blockout Cube Inspector. Drag a colored handle along its local axis. The opposite face and transform pivot stay in place. Hold the Unity incremental snapping modifier to use your move increments. Each local dimension has a minimum of 0.01 units.
3. Click **Edit Pivot** to place the origin with a Scene view position handle. Switch handle orientation to **Global** and enable grid snapping to align the pivot to the world grid. For exact placement, enter **Pivot Offset** from the cube center in local units, or choose **Center** or **Base Center**. Pivot edits preserve the cube and its direct children's world placement.
4. Return to Unity's regular Move or Rotate tool and set the Scene view toolbar to **Pivot**. The regular tools and their snapping use the cube's transform origin.

Edit one cube at a time. Each new cube is one GameObject with a Box Collider, Mesh Filter, and Mesh Renderer. Assign materials on the root's Mesh Renderer. In URP the creation menu uses the blue Prototype Grid material when that package is present. Bounds are saved with the collider and each cube rebuilds its own mesh when loaded. The generated mesh needs no separate asset.

For a cube made with the original **Visual** child layout, select its root and click **Convert to Single Object**. Conversion preserves the root, collider, dimensions, pivot, and renderer settings in one Undo step. The tool checks the child layout and references in loaded scenes before removing it. Convert a prefab in Prefab Mode before placing instances. The tool leaves referenced or modified child layouts for manual migration. Older cubes can still use the face and pivot tools with their Visual child.

The tools work on scene cubes and prefab instances in Edit Mode. To change a prefab asset, open it in Prefab Mode. If you add other colliders directly to the cube root, adjust their offsets separately when relocating the pivot.

Resize and pivot edits require nonzero scale. Use uniform ancestor scale when rotating a cube beneath it to avoid shearing the mesh. Unity's Box Collider cannot match a sheared mesh.
