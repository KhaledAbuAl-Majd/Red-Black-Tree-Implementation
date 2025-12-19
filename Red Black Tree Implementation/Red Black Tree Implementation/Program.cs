using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Red_Black_Tree_Implementation
{

    public class RedBlackTree
    {
        private Node root;

        public class Node
        {
            public int Value { get; set; }

            public Node Left, Right, Parent;
            public bool IsRed { get; set; }

            public Node(int value)
            {
                this.Value = value;
                this.IsRed = true;
            }
        }

        public void Insert(int newValue)
        {
            Node newNode = new Node(newValue);

            if (root == null)
            {
                root = newNode;
                root.IsRed = false;
                return;
            }

            Node current = root;
            Node parent = root;

            while (current != null)
            {
                parent = current;
                if (newValue < current.Value)
                    current = current.Left;
                else if (newValue > current.Value)
                    current = current.Right;
                else
                    return;
            }

            newNode.Parent = parent;
            if (newValue < parent.Value)
                parent.Left = newNode;
            else
                parent.Right = newNode;

            FixRotate(newNode);
        }

        private void FixRotate(Node node)
        {
            Node parent = null;
            Node grandParent = null;

            while ((node != root) && (node.IsRed) && (node.Parent.IsRed))
            {
                parent = node.Parent;
                grandParent = parent.Parent;

                if (parent == grandParent.Left)// the parent is the left child - the uncle is the right child
                {
                    var uncle = grandParent.Right;

                    if (uncle != null && uncle.IsRed)// case 2 : uncle is red - recolring parent, grandparent, uncle
                    {
                        grandParent.IsRed = true;
                        parent.IsRed = false;
                        uncle.IsRed = false;
                        node = grandParent;
                    }
                    else // uncle is black or Nil
                    {
                        //case 3 : uncle is black and triangle (new node is the opposite direction of parent "right")
                        if (node == parent.Right)
                        {
                            // with traingle: rotate parent to the opposite direction of the new node - to make it as line and apply the case 4(line)
                            RotateLeft(parent);
                            node = parent;
                            parent = node.Parent;
                        }

                        // case 4 : uncle is black and line (new node is the same direction of parent "left")
                        // rotate the grandParent to the opposite direction "right" and recolor the original parent, grandParent

                        RotateRight(grandParent);
                        //grandParent.IsRed = !grandParent.IsRed;
                        //parent.IsRed = !parent.IsRed;

                        (grandParent.IsRed, parent.IsRed) = (parent.IsRed, grandParent.IsRed);

                        node = parent;// the new grandParent
                    }
                }
                else// the parent at right
                {
                    var uncle = grandParent.Left;

                    if (uncle != null && uncle.IsRed)// case 2 : uncle is red - recolring parent, grandparent, uncle
                    {
                        grandParent.IsRed = true;
                        parent.IsRed = false;
                        uncle.IsRed = false;
                        node = grandParent;
                    }
                    else // uncle is black or Nil
                    {
                        //case 3 : uncle is black and triangle (new node is the opposite direction of parent "left")
                        if (node == parent.Left)
                        {
                            // with traingle: rotate parent to the opposite direction of the new node - to make it as line and apply the case 4(line)
                            RotateRight(parent);
                            node = parent;
                            parent = node.Parent;
                        }

                        // case 4 : uncle is black and line (new node is the same direction of parent "right")
                        // rotate the grandParent to the opposite direction "left" and recolor the original parent, grandParent

                        RotateLeft(grandParent);
                        //grandParent.IsRed = !grandParent.IsRed;
                        //parent.IsRed = !parent.IsRed;

                        (grandParent.IsRed, parent.IsRed) = (parent.IsRed, grandParent.IsRed);

                        node = parent;// the new grandParent
                    }
                }

                root.IsRed = false;
            }
        }

        private void RotateLeft(Node node)
        {
            Node right = node.Right;
            node.Right = right.Left;

            if (node.Right != null)
                node.Right.Parent = node;

            right.Parent = node.Parent;

            if (node.Parent == null)//node is the root
                root = right;
            else if (node == node.Parent.Left) // the node is the left child to its parent
                node.Parent.Left = right;
            else
                node.Parent.Right = right;//the node is the right child to its parent

            right.Left = node;
            node.Parent = right;
        }

        private void RotateRight(Node node)
        {
            Node left = node.Left;
            node.Left = left.Right;

            if (node.Left != null)
                node.Left.Parent = node;

            left.Parent = node.Parent;

            if (node.Parent == null)
                root = left;
            else if (node == node.Parent.Left)
                node.Parent.Left = left;
            else
                node.Parent.Right = left;

            left.Right = node;
            node.Parent = left;
        }

        // Public method to print the tree
        public void PrintTree()
        {
            PrintHelper(root, "", true);
        }

        // Helper method to print the tree
        private void PrintHelper(Node node, string indent, bool last)
        {
            if (node != null)
            {
                Console.Write(indent);
                if (last)
                {
                    Console.Write("R----");
                    indent += "   ";
                }
                else
                {
                    Console.Write("L----");
                    indent += "|  ";
                }
                var color = node.IsRed ? "RED" : "BLK";
                Console.WriteLine(node.Value + "(" + color + ")");
                PrintHelper(node.Left, indent, false);
                PrintHelper(node.Right, indent, true);
            }
        }

        private Node FindNode(Node searchInNode, int value)
        {
            if (searchInNode == null || value == searchInNode.Value)
                return searchInNode;

            if (value < searchInNode.Value)
                return FindNode(searchInNode.Left, value);
            else
                return FindNode(searchInNode.Right, value);
        }

        public Node Find(int value)
        {
            return FindNode(root, value);
        }

        public bool Delete(int value)
        {
            var nodeToDelete = Find(value);

            if (nodeToDelete is null)
                return false;

            DeleteNode(nodeToDelete);
            return true;
        }

        private void DeleteNode(Node nodeToDelete)
        {
            Node child = null;
            bool originalColor = nodeToDelete.IsRed;

            Node parent = nodeToDelete.Parent;
            bool isLeft = false;
            if (parent != null)
                isLeft = parent.Left == nodeToDelete;

            if (nodeToDelete.Left == null)
            {
                child = nodeToDelete.Right;
                Transplant(nodeToDelete, child);
            }
            else if (nodeToDelete.Right == null)
            {
                child = nodeToDelete.Left;
                Transplant(nodeToDelete, child);
            }
            else
            {
                //have 2 children - get in order successor
                var successor = Minumum(nodeToDelete.Right);
                originalColor = successor.IsRed;//becuase successer will take "node to delete" position and color so the change at successor original place
                child = successor.Right;//successor is the smallest right child so it doesn't have a left child

                if (child is null)
                {
                    parent = successor.Parent;
                    isLeft = false;
                }

                if (successor.Parent != nodeToDelete)
                {
                    Transplant(successor, child);
                    successor.Right = nodeToDelete.Right;
                    successor.Right.Parent = successor;
                }

                Transplant(nodeToDelete, successor);
                successor.Left = nodeToDelete.Left;
                if (successor.Left != null)
                    successor.Left.Parent = successor;
                successor.IsRed = nodeToDelete.IsRed;
            }

            if (!originalColor)// if changedColor is black and child is not 
            {
                if (child == null)
                {
                    Node tmp = new Node(-1) { Parent = parent, IsRed = false };
                    if (isLeft)
                        parent.Left = tmp;
                    else
                        parent.Right = tmp;

                    FixDelete(tmp, true);
                }
                else
                    FixDelete(child, false);
            }

        }

        private void Transplant(Node target, Node with)
        {
            if (target == null)
                return;

            if (target.Parent == null)//root
                root = with;
            else if (target.Parent.Left == target)
                target.Parent.Left = with;
            else
                target.Parent.Right = with;

            if (with != null)
                with.Parent = target.Parent;
        }

        private void FixDelete(Node node, bool isNIL)
        {
            while (node != root && !node.IsRed)
            {
                if (node.Parent.Left == node)//node is the left child
                {
                    var sibling = node.Parent.Right;

                    if (sibling.IsRed)//case 1 : sibling is red - convert it to another cases
                    {
                        //rotation between sibling and parent and swap colors between them
                        (sibling.IsRed, node.Parent.IsRed) = (node.Parent.IsRed, sibling.IsRed);
                        //sibling at right
                        RotateLeft(node.Parent);
                        sibling = node.Parent.Right;
                    }

                    //case 2.1: sibling is black && both children is black (or NIL)
                    if ((sibling.Left == null || !sibling.Left.IsRed) && (sibling.Right == null || !sibling.Right.IsRed))
                    {
                        //color sibling with red && raise double black to parent
                        sibling.IsRed = true;
                        node = sibling.Parent;
                        //only one will continue iteration
                    }
                    else//case 2.2 sibling is black and at least of children is red
                    {
                        //case 2.2.2 the red one is the near child(left) (the far(right) is black)
                        if (sibling.Right == null || !sibling.Right.IsRed)
                        {
                            //convert it to case 2.2.1 make the far child is red
                            sibling.IsRed = true;
                            RotateRight(sibling);
                            sibling = node.Parent.Right;
                            sibling.IsRed = false;
                        }

                        //case 2.2.1 the far child is red

                        sibling.IsRed = sibling.Parent.IsRed;
                        sibling.Parent.IsRed = false;
                        sibling.Right.IsRed = false;
                        RotateLeft(node.Parent);

                        if (isNIL)
                        {
                            node.Parent.Left = null;
                            node.Parent = null;
                            node = null;

                        }

                        node = root;
                    }

                }
                else//node is the right child
                {
                    var sibling = node.Parent.Left;

                    if (sibling.IsRed)//case 1 : sibling is red - convert it to another cases
                    {
                        //rotation between sibling and parent and swap colors between them
                        (sibling.IsRed, node.Parent.IsRed) = (node.Parent.IsRed, sibling.IsRed);
                        //sibling at right
                        RotateRight(node.Parent);
                        sibling = node.Parent.Left;
                    }

                    //case 2.1: sibling is black && both children is black (or NIL)
                    if ((sibling.Left == null || !sibling.Left.IsRed) && (sibling.Right == null || !sibling.Right.IsRed))
                    {
                        //color sibling with red && raise double black to parent
                        sibling.IsRed = true;
                        node = sibling.Parent;
                        //only one will continue iteration
                    }
                    else//case 2.2 sibling is black and at least of children is red
                    {
                        //case 2.2.2 the red one is the near child(right) (the far(left) is black)
                        if (sibling.Left == null || !sibling.Right.IsRed)
                        {
                            //convert it to case 2.2.1 make the far child is red
                            sibling.IsRed = true;
                            RotateLeft(sibling);
                            sibling = node.Parent.Left;
                            sibling.IsRed = false;
                        }

                        //case 2.2.1 the far child is red

                        sibling.IsRed = sibling.Parent.IsRed;
                        sibling.Parent.IsRed = false;
                        sibling.Left.IsRed = false;
                        RotateRight(node.Parent);

                        if (isNIL)
                        {
                            node.Parent.Right = null;
                            node.Parent = null;
                            node = null;
                        }

                        node = root;
                    }
                }
            }

            node.IsRed = false;//becuase deleted node was black so we sure that the sucessor is black
        }

        private Node Minumum(Node node)
        {
            Node current = node;

            while (current.Left != null)
                current = current.Left;

            return current;
        }
    }

    internal class Program
    {
        static void Main()
        {
            RedBlackTree rbTree = new RedBlackTree();

            // Test values to be inserted into the tree
            int[] values = { 10, 20, 30, 15, 25, 35, 5, 19 };
            foreach (var value in values)
            {
                //  Console.WriteLine($"Inserting {value} to the tree\n");
                rbTree.Insert(value);

            }
            rbTree.PrintTree();
            Console.WriteLine("\n--------------------------------\n");

            // Search for a value in the tree
            int searchValue = 15;
            RedBlackTree.Node foundNode = rbTree.Find(searchValue);
            if (foundNode != null)
            {
                Console.WriteLine($"Node with value {searchValue} found with color {(foundNode.IsRed ? "RED" : "BLACK")}");
            }
            else
            {
                Console.WriteLine($"Node with value {searchValue} not found");
            }

            searchValue = 100;
            foundNode = rbTree.Find(searchValue);
            if (foundNode != null)
            {
                Console.WriteLine($"Node with value {searchValue} found with color {(foundNode.IsRed ? "RED" : "BLACK")}");
            }
            else
            {
                Console.WriteLine($"Node with value {searchValue} not found");
            }
            Console.WriteLine("\n--------------------------------\n");

            //Deleting Node 250
            if (rbTree.Delete(250))
            {
                Console.WriteLine("After deleting 250:");
                rbTree.PrintTree();
            }
            else
                Console.WriteLine("No node deleted could not find 250");

            Console.WriteLine("\n--------------------------------\n");

            //Delete Node 5
            if (rbTree.Delete(5))
            {
                Console.WriteLine("After deleting 5:");
                rbTree.PrintTree();
            }
            else
                Console.WriteLine("No node delete could not find 5");
        }
    }
}
