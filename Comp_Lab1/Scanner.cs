using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using System.Collections.Generic;
using System.Text.RegularExpressions;
namespace Comp_Lab1
{
// Типы токенов
    public enum TokenType { Number, Id, Plus, Minus, Mul, Div, Mod, LPar, RPar, End, Error }

// Класс токена с поддержкой позиции для вашей таблицы dgvErrors
    public class Token
    {
        public TokenType Type { get; set; }
        public string Value { get; set; }
        public int Line { get; set; }      // Номер строки (начиная с 1)
        public int StartPos { get; set; }  // Позиция начала в строке (начиная с 1)
    
        // Добавляем это свойство, чтобы dgvErrors_CellClick его видел
        public int EndPos => StartPos + (Value?.Length ?? 0) - 1; 

        public Token(TokenType type, string value, int line = 1, int startPos = 0)
        {
            Type = type;
            Value = value;
            Line = line;
            StartPos = startPos;
        }
    }

// Класс ошибки парсинга
    public class ParseError
    {
        public string Message { get; set; }
        public Token Token { get; set; }

        public ParseError(string message, Token token)
        {
            Message = message;
            Token = token;
        }
    }
    public class Scanner
{
    private readonly string _input;

    public Scanner(string input)
    {
        _input = input;
    }

    public List<Token> Analyze()
    {
        var tokens = new List<Token>();
        // Регулярное выражение для всех лексем
        var pattern = @"([0-9]+)|([a-zA-Z][a-zA-Z0-9_]*)|(\+)|(\-)|(\*)|(\/)|(%)|(\()|(\))|([ \t\r\n]+)|(.)";
        var matches = Regex.Matches(_input, pattern);

        int currentLine = 1;
        int currentPos = 1;

        foreach (Match m in matches)
        {
            string val = m.Value;
            Token token = null;

            if (m.Groups[1].Success) token = new Token(TokenType.Number, val, currentLine, currentPos);
            else if (m.Groups[2].Success) token = new Token(TokenType.Id, val, currentLine, currentPos);
            else if (m.Groups[3].Success) token = new Token(TokenType.Plus, val, currentLine, currentPos);
            else if (m.Groups[4].Success) token = new Token(TokenType.Minus, val, currentLine, currentPos);
            else if (m.Groups[5].Success) token = new Token(TokenType.Mul, val, currentLine, currentPos);
            else if (m.Groups[6].Success) token = new Token(TokenType.Div, val, currentLine, currentPos);
            else if (m.Groups[7].Success) token = new Token(TokenType.Mod, val, currentLine, currentPos);
            else if (m.Groups[8].Success) token = new Token(TokenType.LPar, val, currentLine, currentPos);
            else if (m.Groups[9].Success) token = new Token(TokenType.RPar, val, currentLine, currentPos);
            else if (m.Groups[10].Success)
            {
                // Обработка переносов строк для счетчика
                foreach (char c in val)
                {
                    if (c == '\n') { currentLine++; currentPos = 1; }
                    else currentPos++;
                }
                continue; // Пропускаем пробелы
            }
            else if (m.Groups[11].Success) 
            {
                // Неизвестный символ (ошибка лексера, сразу добавляем как токен-ошибку)
                token = new Token(TokenType.Error, val, currentLine, currentPos);
            }

            if (token != null)
            {
                tokens.Add(token);
                currentPos += val.Length;
            }
        }

        tokens.Add(new Token(TokenType.End, "EOF", currentLine, currentPos));
        return tokens;
    }
}
}