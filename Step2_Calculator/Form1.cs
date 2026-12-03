using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Step2_Calculator
{
	public partial class Form1 : Form
	{
		public Form1()
		{
			InitializeComponent();
			KeyPreview = true;
			KeyDown += Form1_KeyDown;
			btn0.Click += Btn0_Click;
			btn1.Click += Btn1_Click;
			btn2.Click += Btn2_Click;
			btn3.Click += Btn3_Click;
			btn4.Click += Btn4_Click;
			btn5.Click += Btn5_Click;
			btn6.Click += Btn6_Click;
			btn7.Click += Btn7_Click;
			btn8.Click += Btn8_Click;
			btn9.Click += Btn9_Click;
			btnDel.Click += BtnDel_Click;
			btnLParen.Click += BtnLParen_Click;
			btnRParen.Click += BtnRParen_Click;
			btnAdd.Click += BtnAdd_Click;
			btnSub.Click += BtnSub_Click;
			btnMulti.Click += BtnMulti_Click;
			btnDiv.Click += BtnDiv_Click;
			btnBack.Click += BtnBack_Click;
			btnClear.Click += BtnClear_Click;
			btnEqual.Click += BtnEqual_Click;
			tboxScreen.TextChanged += TboxScreen_TextChanged;
		}

		private void TboxScreen_TextChanged(object sender, EventArgs e)
		{
			int _pos = tboxScreen.SelectionStart;
			bool hasDot = false;
			if (_pos > 0 && tboxScreen.Text[_pos - 1] == '.')
			{
				int start = _pos - 1;
				while (start > 0 && (tboxScreen.Text[start - 1] == '.' || char.IsDigit(tboxScreen.Text[start - 1])))
				{
					start--;
					if (tboxScreen.Text[start] == '.')
					{
						hasDot = true;
					}
				}
				if (hasDot)
				{
					tboxScreen.Text = tboxScreen.Text.Remove(_pos - 1, 1);
					tboxScreen.SelectionStart = _pos - 1;
				}
			}
		}

		private void BtnRParen_Click(object sender, EventArgs e)
		{
			tboxScreen.AppendText(")");
		}

		private void BtnLParen_Click(object sender, EventArgs e)
		{
			tboxScreen.AppendText("(");
		}

		private void BtnEqual_Click(object sender, EventArgs e)
		{
			try
			{
				if (tboxScreen.Text.Length > 0)
				{
					decimal result = Calc.Evaluate(tboxScreen.Text);
					tboxScreen.Text = result.ToString("0.####");
				}
			}
			catch (Exception ex) {
				MessageBox.Show(ex.Message,"发生错误");
			}
		}

		private void BtnClear_Click(object sender, EventArgs e)
		{
			tboxScreen.Clear();
		}

		private void BtnBack_Click(object sender, EventArgs e)
		{
			if (tboxScreen.Text.Length > 0)
			{
				tboxScreen.Text = tboxScreen.Text.Substring(0, tboxScreen.Text.Length - 1);
			}
		}

		private void BtnDiv_Click(object sender, EventArgs e)
		{
			tboxScreen.AppendText("/");
		}

		private void BtnMulti_Click(object sender, EventArgs e)
		{
			tboxScreen.AppendText("*");
		}

		private void BtnSub_Click(object sender, EventArgs e)
		{
			tboxScreen.AppendText("-");
		}

		private void BtnAdd_Click(object sender, EventArgs e)
		{
			tboxScreen.AppendText("+");
		}

		private void BtnDel_Click(object sender, EventArgs e)
		{
			tboxScreen.AppendText(".");
		}

		private void Btn9_Click(object sender, EventArgs e)
		{
			tboxScreen.AppendText("9");
		}

		private void Btn8_Click(object sender, EventArgs e)
		{
			tboxScreen.AppendText("8");
		}

		private void Btn7_Click(object sender, EventArgs e)
		{
			tboxScreen.AppendText("7");
		}

		private void Btn6_Click(object sender, EventArgs e)
		{
			tboxScreen.AppendText("6");
		}

		private void Btn5_Click(object sender, EventArgs e)
		{
			tboxScreen.AppendText("5");
		}

		private void Btn4_Click(object sender, EventArgs e)
		{
			tboxScreen.AppendText("4");
		}

		private void Btn3_Click(object sender, EventArgs e)
		{
			tboxScreen.AppendText("3");
		}

		private void Btn2_Click(object sender, EventArgs e)
		{
			tboxScreen.AppendText("2");
		}

		private void Btn0_Click(object sender, EventArgs e)
		{
			tboxScreen.AppendText("0");
		}

		private void Btn1_Click(object sender, EventArgs e)
		{
			tboxScreen.AppendText("1");
		}

		private void Form1_KeyDown(object sender, KeyEventArgs e)
		{
			switch (e.KeyCode)
			{
				case Keys.Back:
					btnBack.PerformClick();
					break;
				case Keys.D0:
					if(e.Shift)btnRParen.PerformClick();
					else btn0.PerformClick();
					break;
				case Keys.NumPad0:
					btn0.PerformClick();
					break;
				case Keys.D1:
				case Keys.NumPad1:
					btn1.PerformClick();
					break;
				case Keys.D2:
				case Keys.NumPad2:
					btn2.PerformClick();
					break;
				case Keys.D3:
				case Keys.NumPad3:
					btn3.PerformClick();
					break;
				case Keys.D4:
				case Keys.NumPad4:
					btn4.PerformClick();
					break;
				case Keys.D5:
				case Keys.NumPad5:
					btn5.PerformClick();
					break;
				case Keys.D6:
				case Keys.NumPad6:
					btn6.PerformClick();
					break;
				case Keys.D7:
				case Keys.NumPad7:
					btn7.PerformClick();
					break;
				case Keys.D8:
					if (e.Shift) btnMulti.PerformClick();
					else btn8.PerformClick();
					break;
				case Keys.NumPad8:
					btn8.PerformClick();
					break;
				case Keys.D9:
					if(e.Shift)btnLParen.PerformClick();
					else btn9.PerformClick();
					break;
				case Keys.NumPad9:
					btn9.PerformClick();
					break;
				case Keys.Decimal:
					btnDel.PerformClick();
					break;
				case Keys.C:
					btnClear.PerformClick();
					break;
				case Keys.Multiply:
					btnMulti.PerformClick();
					break;
				case Keys.Add:
					btnAdd.PerformClick();
					break;
				case Keys.Subtract:
					btnSub.PerformClick();
					break;
				case Keys.Divide:
					btnDiv.PerformClick();
					break;
				case Keys.Oemplus:
					if(e.Shift)btnAdd.PerformClick();
					else btnEqual.PerformClick();
					break;
				default:
					break;
				}
		}
	}
	public enum TokenType
	{
		Number,
		Plus,
		Minus,
		Multiply,
		Divide,
		LParen,
		RParen,
		End
	}
	public readonly struct Token
	{
		private readonly TokenType tokenType;
		private readonly decimal value;
		public Token(TokenType tokenType,decimal value)
		{
			this.tokenType = tokenType;
			this.value = value;
		}
		public TokenType TokenType { get { return tokenType; } }
		public decimal Value { get { return value; } }
	}
	public sealed class Tokenizer
	{
		private readonly string _s;
		private int _pos;
		public Tokenizer(string s)=>_s = s ?? string.Empty;
		public Token Next()
		{
			while (_pos < _s.Length && char.IsWhiteSpace(_s[_pos])) _pos++;
			if (_pos >= _s.Length)return new Token(TokenType.End,0);
			char c = _s[_pos];
			_pos++;
			switch (c)
			{
				case '+':
					return new Token(TokenType.Plus,0);
				case '-':
					return new Token(TokenType.Minus,0);
				case '*':
					return new Token(TokenType.Multiply,0);
				case '/':
					return new Token(TokenType.Divide,0);
				case '(':
					return new Token(TokenType.LParen,0);
				case ')':
					return new Token(TokenType.RParen,0);
				default:
					break;
			}
			if(char.IsDigit(c)||c == '.')
			{
				int start = _pos - 1;
				while (_pos < _s.Length && (char.IsDigit(_s[_pos]) || _s[_pos] == '.')) _pos++;
				var text = _s.Substring(start,_pos - start);
				if(!decimal.TryParse(text,NumberStyles.Number,CultureInfo.InvariantCulture,out var v))
				{
					throw new FormatException($"无效的数字：\"{text}\"（位置 {start}）");
				}
				return new Token(TokenType.Number,v);
			}
			throw new FormatException($"非法字符：\"{c}\"（位置 {_pos - 1}）");
		}
	}
	public sealed class ExpressionParser
	{
		private readonly Tokenizer _tokenizer;
		private Token _current;
		public ExpressionParser(string input)
		{
			_tokenizer = new Tokenizer(input);
			_current = _tokenizer.Next();
		}
		private void Advance()=>_current = _tokenizer.Next();
		public decimal Parse()
		{
			var value = ParseExpr();
			if (_current.TokenType != TokenType.End)
				throw new FormatException($"表达式末尾存在多余内容：{_current.TokenType}");
			return value;
		}
		private decimal ParseExpr()
		{
			decimal left = ParseTerm();
			while (_current.TokenType is TokenType.Plus || _current.TokenType is TokenType.Minus)
			{
				var op = _current.TokenType;
				Advance();
				decimal right = ParseTerm();
				left = op == TokenType.Plus ? left + right : left - right;
			}
			return left;
		}

		private decimal ParseTerm()
		{
			decimal left = ParseUnary();
			while (_current.TokenType is TokenType.Multiply || _current.TokenType is  TokenType.Divide)
			{
				var op = _current.TokenType;
				Advance();
				decimal right = ParseUnary();
				if(op == TokenType.Multiply) left *= right;
				else
				{
					if (right == 0m) throw new DivideByZeroException("除数为零");
					left /= right;
				}
			}
			return left;
		}
		private decimal ParseUnary()
		{
			if(_current.TokenType == TokenType.Plus) { Advance();return ParseUnary();}
			if(_current.TokenType == TokenType.Minus) {  Advance();return -ParseUnary();}
			return ParsePrimary();
		}
		private decimal ParsePrimary()
		{
			if(_current.TokenType == TokenType.Number)
			{
				var v = _current.Value;
				Advance();
				return v;
			}
			if (_current.TokenType == TokenType.LParen)
			{
				Advance();
				var v = ParseExpr();
				if (_current.TokenType != TokenType.RParen)
					throw new FormatException("缺少右括号 ')'");
				Advance();
				return v;
			}
			throw new FormatException($"意外的符号：{_current.TokenType}");
		}
	}
	public static class Calc
	{
		public static decimal Evaluate(string expr) => new ExpressionParser(expr).Parse();
	}
}
