using System.Collections.Generic;
using System.Linq;

namespace Comp_Lab1
{
    public class Parser
{
    private readonly List<Token> _tokens;
    private int _pos;
    private int _tempCount;

    // Публичные свойства для результатов
    public List<ParseError> Errors { get; private set; }
    public List<string[]> Tetrads { get; private set; }
    public List<string> Poliz { get; private set; }

    public Parser(List<Token> tokens)
    {
        _tokens = tokens;
        Errors = new List<ParseError>();
        Tetrads = new List<string[]>();
        Poliz = new List<string>();
        _pos = 0;
        _tempCount = 1;
    }

    public void Analyze()
    {
        if (_tokens.Count == 0) return;

        // Сначала проверим, не принес ли Scanner лексические ошибки
        foreach (var token in _tokens)
        {
            if (token.Type == TokenType.Error)
            {
                Errors.Add(new ParseError($"Недопустимый символ: '{token.Value}'", token));
            }
        }

        if (Errors.Count > 0) return; // Если есть лексические ошибки, парсинг не начинаем

        try
        {
            ParseE();
            
            // Если после разбора выражения остались лишние символы (не EOF)
            if (_pos < _tokens.Count - 1)
            {
                AddError("Лишние символы в конце выражения.", _tokens[_pos]);
            }
        }
        catch (Exception ex)
        {
            // Перехватываем критические ошибки разбора (неожиданный конец и т.д.)
            if (_pos < _tokens.Count)
                AddError(ex.Message, _tokens[_pos]);
            else
                AddError(ex.Message, _tokens[_tokens.Count - 1]);
        }
    }

    private void AddError(string message, Token token)
    {
        Errors.Add(new ParseError(message, token));
    }

    // --- Правила рекурсивного спуска ---

    // E -> TA
    private string ParseE()
    {
        string left = ParseT();
        return ParseA(left);
    }

    // A -> + TA | - TA | ε
    private string ParseA(string left)
    {
        if (_pos < _tokens.Count && (_tokens[_pos].Type == TokenType.Plus || _tokens[_pos].Type == TokenType.Minus))
        {
            Token op = _tokens[_pos++];
            string right = ParseT();
            string temp = "t" + (_tempCount++);
            
            Tetrads.Add(new string[] { op.Value, left, right, temp });
            Poliz.Add(op.Value);
            
            return ParseA(temp); // Левоассоциативность
        }
        return left;
    }

    // T -> FB
    private string ParseT()
    {
        string left = ParseF();
        return ParseB(left);
    }

    // B -> * FB | / FB | % FB | ε
    private string ParseB(string left)
    {
        if (_pos < _tokens.Count && (_tokens[_pos].Type == TokenType.Mul || _tokens[_pos].Type == TokenType.Div || _tokens[_pos].Type == TokenType.Mod))
        {
            Token op = _tokens[_pos++];
            string right = ParseF();
            string temp = "t" + (_tempCount++);
            
            Tetrads.Add(new string[] { op.Value, left, right, temp });
            Poliz.Add(op.Value);
            
            return ParseB(temp);
        }
        return left;
    }

    // F -> num | id | (E)
    private string ParseF()
    {
        if (_pos >= _tokens.Count) throw new Exception("Неожиданный конец выражения.");

        Token current = _tokens[_pos];

        if (current.Type == TokenType.Number || current.Type == TokenType.Id)
        {
            Poliz.Add(current.Value);
            _pos++;
            return current.Value;
        }
        else if (current.Type == TokenType.LPar)
        {
            _pos++; // пропускаем '('
            string res = ParseE();
            
            if (_pos >= _tokens.Count || _tokens[_pos].Type != TokenType.RPar)
            {
                AddError("Ожидалась закрывающая скобка ')'", current);
                return res; // Пытаемся восстановиться
            }
            _pos++; // пропускаем ')'
            return res;
        }
        
        throw new Exception($"Ожидалось число, идентификатор или '('. Встречено: {current.Value}");
    }
}

    
}