
using System.Text;
using System;
using System.Collections;
using System.Collections.Generic;

namespace Lab3_2
{
    
    public class TreeNode<T> where T : class
    {
        public T Data { get; set; }
        public TreeNode<T> Left { get; set; }
        public TreeNode<T> Right { get; set; }

        public TreeNode(T data)
        {
            Data = data;
        }
    }

    
    public class BinaryTree<T> : IEnumerable<T> where T : class, IComparable<T>
    {
        public TreeNode<T> Root { get; private set; }
        private readonly IComparer<T> _comparer;

        
        public BinaryTree(IComparer<T> comparer = null)
        {
            _comparer = comparer ?? Comparer<T>.Default;
        }

        public void Add(T item)
        {
            if (item == null) throw new ArgumentNullException(nameof(item));

            if (Root == null)
            {
                Root = new TreeNode<T>(item);
                return;
            }

            InsertRecursive(Root, item);
        }

        private void InsertRecursive(TreeNode<T> current, T item)
        {
            int comparison = _comparer.Compare(item, current.Data);

            if (comparison < 0)
            {
                if (current.Left == null)
                    current.Left = new TreeNode<T>(item);
                else
                    InsertRecursive(current.Left, item);
            }
            else
            {
                if (current.Right == null)
                    current.Right = new TreeNode<T>(item);
                else
                    InsertRecursive(current.Right, item);
            }
        }

       
        public IEnumerator<T> GetEnumerator()
        {
            return new PreOrderTreeEnumerator<T>(Root);
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }
    }

    
    public class PreOrderTreeEnumerator<T> : IEnumerator<T> where T : class
    {
        private readonly TreeNode<T> _root;
        private readonly Stack<TreeNode<T>> _stack;
        private TreeNode<T> _current;

        public PreOrderTreeEnumerator(TreeNode<T> root)
        {
            _root = root;
            _stack = new Stack<TreeNode<T>>();
            Reset();
        }

        public T Current => _current?.Data;

        object IEnumerator.Current => Current;

        public bool MoveNext()
        {
            if (_stack.Count == 0)
            {
                _current = null;
                return false;
            }

            
            _current = _stack.Pop();

            
            if (_current.Right != null)
                _stack.Push(_current.Right);

            if (_current.Left != null)
                _stack.Push(_current.Left);

            return true;
        }

        public void Reset()
        {
            _stack.Clear();
            _current = null;
            if (_root != null)
            {
                _stack.Push(_root);
            }
        }

        public void Dispose()
        {
            _stack.Clear();
        }
    }
}