namespace Issues.Easy;

// Пройдём по строке символ за символом.
//  Если это открывающая скобка ((, [, {), поместите её в стек.
//  Если это закрывающая скобка (), ], }):
//  Проверяем, пуст ли стек -> если да, возвращаем False.
//  В противном случае, удалите элемент из стека и убедитесь, что удаленный элемент закрывающая скобка.
//  Если совпадение не найдено, вернуть False.
//  В конце, если стек пуст, вернуть True; в противном случае — False.

public class Solution 
{
    public bool IsValid(string s)
    {
        Stack<char> stack = new Stack<char>();
        foreach (var ch in s)
        {
            if (ch == '(' || ch == '{' || ch == '[')
            {
                stack.Push(ch);
            }
            else
            {
                if (stack.Count == 0) return false;
                
                char top = stack.Pop();
                if (top != '(' && ch == ')') return false;
                if (top != '{' && ch == '}') return false;
                if (top != '[' && ch == ']') return false;
            }
        }
        
        return stack.Count == 0;
    }
}