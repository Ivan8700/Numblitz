using System.Collections.Generic;
using UnityEngine;

public class ProjectileStack 
{
    private List<int> stack = new List<int>();

    // shortcuts
    public bool IsEmpty => stack.Count == 0;
    public int Count => stack.Count;
    
    public void Push(int n) => stack.Add(n);

    public void Clear() => stack.Clear();

    // Pop from front (index 0)
    public int Pop()
    {
        if (IsEmpty)
            return -1;

        int top = stack[0];
        stack.RemoveAt(0);
        return top;
    }

    // Peek front
    public int Top()
    {
        if (IsEmpty) return -1;
        return stack[0];
    }
    
    public void PushToTop(int number)
    {
        stack.Insert(0, number);
    }
    public bool SetTop(int number)
    {       
        stack[0] = number;
        return true;
    }
}
