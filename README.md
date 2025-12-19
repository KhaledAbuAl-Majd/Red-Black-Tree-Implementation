# Red-Black Tree (C#)

This is a straightforward and well-commented implementation of a **Red-Black Tree** in C#. It handles the core logic for maintaining a balanced binary search tree during both insertions and deletions.

## Features
* **Full Balanced Logic:** Implements all four cases for insertion and deletion fix-ups.
* **Null Safety:** Uses a custom approach to handle leaf (null) nodes, preventing common runtime errors during rebalancing.
* **Simple & Readable:** The code is structured to be easy to follow, with clear logic for rotations and recoloring.

## Main Functionalities
* `Insert(int value)`: Adds a new node and restores tree properties.
* `Delete(int value)`: Removes a node and rebalances the tree using the in-order successor.
* `Find(int value)`: Standard BST search to locate a node.
* `PrintTree()`: Visual representation of the tree in the console.