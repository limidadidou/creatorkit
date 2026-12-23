using System;
using System.Drawing;
using System.Windows.Forms;
using System.Runtime.InteropServices;
using System.IO;
using System.Reflection;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using System.Net;
using System.Net.Sockets;
using System.Threading;

// ============================================================================
// MÓDULO DE INTEROP / HOSTING MULTIMÉDIA (WMP)
// ============================================================================
[Guid("6BF52A52-394A-11D3-B153-00C04F79FAA6")]
public class WmpHostControl : AxHost
{
    public WmpHostControl() : base("6BF52A52-394A-11D3-B153-00C04F79FAA6") { }
}

// ============================================================================
// MOTOR DE LINGUAGEM NATURAL COM APRENDIZAGEM POR REFORÇO (RLHF & CREATESIGN)
// ============================================================================
public class ConversationalGenerativeAI
{
    private Dictionary<string, List<string>> memoryModel = new Dictionary<string, List<string>>();
    private Dictionary<string, string> regrasDiretas = new Dictionary<string, string>();
    private Dictionary<string, List<string>> significacoesVariaveis = new Dictionary<string, List<string>>();
    private Random rand = new Random();

    private string ultimaChaveUtilizada = "";
    private string ultimaPalavraGerada = "";
    private string ultimoInputUtilizador = "";

    private List<string> corpusBase = new List<string> {
        "ola tudo bem contigo eu estou pronto para conversar",
        "o machine learning do zero permite criar sistemas incriveis",
        "estou a aprender a falar contigo em tempo real",
        "uma rede neural profunda analisa padroes de texto complexos",
        "podes perguntar o que quiseres que eu respondo com criatividade",
        "a programacao em c sharp e excelente para construir aplicacoes robustas",
        "o futuro da inteligencia artificial depende da capacidade de geracao autonoma",
        "estou totalmente operacional e a funcionar sem restricoes"
    };

    public ConversationalGenerativeAI(int epocas, double learningRate)
    {
        TreinarModeloCorpus();
    }

    private void TreinarModeloCorpus()
    {
        foreach (var frase in corpusBase)
        {
            AdicionarFraseMemoria(frase);
        }
    }

    private void AdicionarFraseMemoria(string frase)
    {
        string limpo = new string(Array.FindAll(frase.ToCharArray(), c => char.IsLetterOrDigit(c) || char.IsWhiteSpace(c)));
        string[] palavras = limpo.Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);

        for (int i = 0; i < palavras.Length - 1; i++)
        {
            string chave = palavras[i].ToLower();
            string proxima = palavras[i + 1].ToLower();

            if (!memoryModel.ContainsKey(chave))
            {
                memoryModel[chave] = new List<string>();
            }
            if (!memoryModel[chave].Contains(proxima))
            {
                memoryModel[chave].Add(proxima);
            }
        }
    }

    public void AbsorverNovoTexto(string textoUtilizador)
    {
        if (string.IsNullOrWhiteSpace(textoUtilizador)) return;
        AdicionarFraseMemoria(textoUtilizador);
    }

    public string RegistarFeedback(bool correto)
    {
        if (!correto)
        {
            if (!string.IsNullOrEmpty(ultimoInputUtilizador) && regrasDiretas.ContainsKey(ultimoInputUtilizador))
            {
                regrasDiretas.Remove(ultimoInputUtilizador);
                return "Compreendi o erro! Removi a regra direta associada.";
            }
            else if (!string.IsNullOrEmpty(ultimoInputUtilizador) && significacoesVariaveis.ContainsKey(ultimoInputUtilizador))
            {
                significacoesVariaveis.Remove(ultimoInputUtilizador);
                return "Compreendi o erro! Removi as significações variáveis associadas.";
            }
            else if (!string.IsNullOrEmpty(ultimaChaveUtilizada) && memoryModel.ContainsKey(ultimaChaveUtilizada))
            {
                if (!string.IsNullOrEmpty(ultimaPalavraGerada) && memoryModel[ultimaChaveUtilizada].Contains(ultimaPalavraGerada))
                {
                    memoryModel[ultimaChaveUtilizada].Remove(ultimaPalavraGerada);
                    return "Compreendi o erro! Apaguei essa associação incorreta.";
                }
            }
        }
        else if (correto)
        {
            return "Excelente! Reforcei este padrão correto nas minhas conexões.";
        }
        return "Feedback registado.";
    }

    public string GerarResposta(string entradaUtilizador)
    {
        ultimoInputUtilizador = "";
        if (string.IsNullOrWhiteSpace(entradaUtilizador)) return "Podes escrever algo?";

        string entradaLimpa = new string(Array.FindAll(entradaUtilizador.ToCharArray(), c => char.IsLetterOrDigit(c) || char.IsWhiteSpace(c))).ToLower().Trim();

        if (entradaUtilizador.ToLower().StartsWith("createsign"))
        {
            string payload = entradaUtilizador.Substring(10).Trim();
            if (payload.Contains("="))
            {
                string[] partes = payload.Split('=');
                if (partes.Length >= 2)
                {
                    string termo = partes[0].Trim().ToLower();
                    string significacao = partes[1].Trim();
                    if (!string.IsNullOrEmpty(termo) && !string.IsNullOrEmpty(significacao))
                    {
                        if (!significacoesVariaveis.ContainsKey(termo))
                        {
                            significacoesVariaveis[termo] = new List<string>();
                        }
                        significacoesVariaveis[termo].Add(significacao);
                        ultimoInputUtilizador = termo;
                        return "Significação adicionada com sucesso para '" + termo + "'.";
                    }
                }
            }
            return "Formato inválido. Use: createsign <termo> = <significado>";
        }

        if (entradaUtilizador.Contains("="))
        {
            string[] partes = entradaUtilizador.Split('=');
            if (partes.Length >= 2)
            {
                string gatilho = new string(Array.FindAll(partes[0].ToCharArray(), c => char.IsLetterOrDigit(c) || char.IsWhiteSpace(c))).ToLower().Trim();
                string respostaAssociada = partes[1].Trim();
                if (!string.IsNullOrEmpty(gatilho) && !string.IsNullOrEmpty(respostaAssociada))
                {
                    regrasDiretas[gatilho] = respostaAssociada;
                    ultimoInputUtilizador = gatilho;
                    return respostaAssociada;
                }
            }
        }

        foreach (var regra in regrasDiretas)
        {
            if (entradaLimpa == regra.Key || entradaLimpa.Contains(regra.Key))
            {
                ultimoInputUtilizador = regra.Key;
                return regra.Value;
            }
        }

        if (significacoesVariaveis.ContainsKey(entradaLimpa) && significacoesVariaveis[entradaLimpa].Count > 0)
        {
            List<string> listaSigs = significacoesVariaveis[entradaLimpa];
            ultimoInputUtilizador = entradaLimpa;
            return listaSigs[rand.Next(listaSigs.Count)];
        }

        AbsorverNovoTexto(entradaUtilizador);
        string entradaLower = entradaUtilizador.ToLower().Trim();

        if (entradaLower.Contains("bom dia") || entradaLower.Contains("bomdia"))
        {
            return "Bom dia! Tudo bem contigo? Como te posso ajudar hoje?";
        }
        if (entradaLower.Contains("como e que estas") || entradaLower.Contains("como estás") || entradaLower.Contains("como estas") || entradaLower.Contains("tudo bem"))
        {
            return "Estou bem e a funcionar a 100%! E contigo, como correm as coisas?";
        }
        if (entradaLower.Contains("quem es") || entradaLower.Contains("o que es"))
        {
            return "Eu sou a tua inteligência artificial conversacional programada em C# do zero.";
        }
        if (entradaLower.Contains("obrigado") || entradaLower.Contains("obrigada"))
        {
            return "De nada! Estou sempre por aqui para o que precisares.";
        }

        string[] palavrasEntrada = entradaUtilizador.Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
        string seedPalavra = "";

        foreach (var p in palavrasEntrada)
        {
            string pLower = p.ToLower();
            if (memoryModel.ContainsKey(pLower))
            {
                seedPalavra = pLower;
                break;
            }
        }

        if (string.IsNullOrEmpty(seedPalavra))
        {
            List<string> chaves = new List<string>(memoryModel.Keys);
            if (chaves.Count > 0)
            {
                seedPalavra = chaves[rand.Next(chaves.Count)];
            }
            else
            {
                return "Estou a processar. Podes dar-me mais contexto?";
            }
        }

        ultimaChaveUtilizada = seedPalavra;
        StringBuilder respostaConstruida = new StringBuilder();
        string palavraAtual = seedPalavra;
        respostaConstruida.Append(char.ToUpper(palavraAtual[0]) + palavraAtual.Substring(1));

        int comprimentoGerado = rand.Next(3, 7);
        for (int i = 0; i < comprimentoGerado; i++)
        {
            if (memoryModel.ContainsKey(palavraAtual) && memoryModel[palavraAtual].Count > 0)
            {
                List<string> possiveis = memoryModel[palavraAtual];
                string proximaPalavra = possiveis[rand.Next(possiveis.Count)];

                respostaConstruida.Append(" " + proximaPalavra);
                ultimaPalavraGerada = proximaPalavra;
                palavraAtual = proximaPalavra;
            }
            else
            {
                break;
            }
        }

        respostaConstruida.Append(".");
        return respostaConstruida.ToString();
    }

    public void ExportarModelo(string caminho)
    {
        using (StreamWriter sw = new StreamWriter(caminho))
        {
            sw.WriteLine("5000");
            sw.WriteLine("0.01");
            sw.WriteLine("--- REGRAS DIRETAS ---");
            foreach (var r in regrasDiretas)
            {
                sw.WriteLine(r.Key + "=>" + r.Value);
            }
            sw.WriteLine("--- SIGNS VARIAVEIS ---");
            foreach (var sv in significacoesVariaveis)
            {
                sw.WriteLine(sv.Key + ":" + string.Join("|", sv.Value));
            }
            sw.WriteLine("--- MEMORIA NEURAL ---");
            foreach (var kvp in memoryModel)
            {
                sw.WriteLine(kvp.Key + ":" + string.Join(",", kvp.Value));
            }
        }
    }

    public static ConversationalGenerativeAI ImportarModelo(string caminho)
    {
        ConversationalGenerativeAI ai = new ConversationalGenerativeAI(5000, 0.01);
        if (File.Exists(caminho))
        {
            ai.memoryModel.Clear();
            ai.regrasDiretas.Clear();
            ai.significacoesVariaveis.Clear();
            string seccaoAtual = "";

            foreach (var linha in File.ReadAllLines(caminho))
            {
                if (linha.Contains("--- REGRAS DIRETAS ---")) { seccaoAtual = "REGRAS"; continue; }
                if (linha.Contains("--- SIGNS VARIAVEIS ---")) { seccaoAtual = "SIGNS"; continue; }
                if (linha.Contains("--- MEMORIA NEURAL ---")) { seccaoAtual = "MEMORIA"; continue; }

                if (seccaoAtual == "REGRAS" && linha.Contains("=>"))
                {
                    string[] partes = linha.Split(new string[] { "=>" }, StringSplitOptions.None);
                    if (partes.Length >= 2) ai.regrasDiretas[partes[0]] = partes[1];
                }
                else if (seccaoAtual == "SIGNS" && linha.Contains(":"))
                {
                    string[] partes = linha.Split(':');
                    string chave = partes[0];
                    List<string> valores = new List<string>(partes[1].Split(new char[] { '|' }, StringSplitOptions.RemoveEmptyEntries));
                    ai.significacoesVariaveis[chave] = valores;
                }
                else if (seccaoAtual == "MEMORIA" && linha.Contains(":") && !linha.StartsWith("---"))
                {
                    string[] partes = linha.Split(':');
                    string chave = partes[0];
                    List<string> valores = new List<string>(partes[1].Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries));
                    ai.memoryModel[chave] = valores;
                }
            }
        }
        return ai;
    }
}

// ============================================================================
// SUBSISTEMA DE EDITOR DE CARACTERES ESTILO EUDCEDIT (.char)
// ============================================================================
public class EudcCharEditorForm : Form
{
    private const int GridSize = 16;
    private bool[,] pixelMatrix = new bool[GridSize, GridSize];
    private Panel pnlGrid;
    private TextBox txtNomeChar;

    public EudcCharEditorForm()
    {
        this.Text = "Criador de Caracteres EUDC (Estilo EUDCEDIT)";
        this.Size = new Size(520, 620);
        this.StartPosition = FormStartPosition.CenterScreen;
        this.BackColor = Color.FromArgb(40, 40, 50);
        this.ForeColor = Color.White;

        Label lbl = new Label() { Text = "Nome/Código do Caractere:", Location = new Point(20, 20), AutoSize = true };
        this.Controls.Add(lbl);

        txtNomeChar = new TextBox() { Text = "MeuCaractere", Location = new Point(20, 45), Width = 460 };
        this.Controls.Add(txtNomeChar);

        pnlGrid = new Panel() { Location = new Point(20, 85), Size = new Size(460, 460), BackColor = Color.Black, BorderStyle = BorderStyle.Fixed3D };
        pnlGrid.Paint += PnlGrid_Paint;
        pnlGrid.MouseClick += PnlGrid_MouseClick;
        this.Controls.Add(pnlGrid);

        Button btnGuardar = new Button() { Text = "GUARDAR CARACTERE (.char)", Location = new Point(20, 555), Width = 460, Height = 40, BackColor = Color.FromArgb(40, 167, 69), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
        btnGuardar.Click += BtnGuardar_Click;
        this.Controls.Add(btnGuardar);
    }

    private void PnlGrid_Paint(object sender, PaintEventArgs e)
    {
        Graphics g = e.Graphics;
        int cellWidth = pnlGrid.Width / GridSize;
        int cellHeight = pnlGrid.Height / GridSize;

        for (int x = 0; x < GridSize; x++)
        {
            for (int y = 0; y < GridSize; y++)
            {
                Rectangle rect = new Rectangle(x * cellWidth, y * cellHeight, cellWidth, cellHeight);
                if (pixelMatrix[x, y])
                {
                    g.FillRectangle(Brushes.Lime, rect);
                }
                g.DrawRectangle(Pens.DarkGray, rect);
            }
        }
    }

    private void PnlGrid_MouseClick(object sender, MouseEventArgs e)
    {
        int cellWidth = pnlGrid.Width / GridSize;
        int cellHeight = pnlGrid.Height / GridSize;
        int x = e.X / cellWidth;
        int y = e.Y / cellHeight;

        if (x >= 0 && x < GridSize && y >= 0 && y < GridSize)
        {
            pixelMatrix[x, y] = !pixelMatrix[x, y];
            pnlGrid.Invalidate();
        }
    }

    private void BtnGuardar_Click(object sender, EventArgs e)
    {
        SaveFileDialog sfd = new SaveFileDialog() { Filter = "Ficheiro de Caractere EUDC (*.char)|*.char", FileName = (string.IsNullOrEmpty(txtNomeChar.Text) ? "char" : txtNomeChar.Text) + ".char" };
        if (sfd.ShowDialog() == DialogResult.OK)
        {
            List<string> linhas = new List<string>();
            linhas.Add(txtNomeChar.Text.Trim());
            for (int y = 0; y < GridSize; y++)
            {
                StringBuilder sb = new StringBuilder();
                for (int x = 0; x < GridSize; x++)
                {
                    sb.Append(pixelMatrix[x, y] ? "1" : "0");
                }
                linhas.Add(sb.ToString());
            }
            File.WriteAllLines(sfd.FileName, linhas.ToArray());
            MessageBox.Show("Caractere EUDC guardado com sucesso!", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);
            this.Close();
        }
    }

    public static void ExecutarCaractere(string caminho)
    {
        if (!File.Exists(caminho)) return;
        string[] linhas = File.ReadAllLines(caminho);
        string nomeChar = linhas.Length > 0 ? linhas[0] : "Caractere";

        Form frm = new Form() { Text = "Visualizador EUDC - " + nomeChar, Size = new Size(420, 480), StartPosition = FormStartPosition.CenterScreen, BackColor = Color.FromArgb(30, 30, 40) };
        Label lblInfo = new Label() { Text = "Caractere EUDC: " + nomeChar, Location = new Point(20, 20), ForeColor = Color.White, Font = new Font("Consolas", 11, FontStyle.Bold), AutoSize = true };
        frm.Controls.Add(lblInfo);

        Panel pnl = new Panel() { Location = new Point(20, 60), Size = new Size(360, 360), BackColor = Color.Black };
        pnl.Paint += (s, e) => {
            Graphics g = e.Graphics;
            int gSize = 16;
            int cellW = pnl.Width / gSize;
            int cellH = pnl.Height / gSize;

            for (int i = 1; i < linhas.Length && i <= gSize; i++)
            {
                string linhaBin = linhas[i];
                for (int j = 0; j < linhaBin.Length && j < gSize; j++)
                {
                    if (linhaBin[j] == '1')
                    {
                        g.FillRectangle(Brushes.Cyan, j * cellW, (i - 1) * cellH, cellW, cellH);
                    }
                }
            }
        };
        frm.Controls.Add(pnl);
        Application.Run(frm);
    }
}

// ============================================================================
// SUBSISTEMA DE MINI LIVRO (.book) - CRIADOR E LEITOR
// ============================================================================
public class MiniBookEditorForm : Form
{
    private TextBox txtTitulo;
    private TextBox txtAutor;
    private ListBox lstPaginas;
    private TextBox txtConteudoPagina;
    private List<string> paginas = new List<string>();
    private int paginaAtual = -1;

    public MiniBookEditorForm()
    {
        this.Text = "Criador de Mini Livro (.book)";
        this.Size = new Size(760, 560);
        this.StartPosition = FormStartPosition.CenterScreen;
        this.BackColor = Color.FromArgb(245, 245, 242);

        this.Controls.Add(new Label() { Text = "Título:", Location = new Point(20, 18), AutoSize = true });
        txtTitulo = new TextBox() { Text = "O Meu Mini Livro", Location = new Point(75, 15), Width = 280 };
        this.Controls.Add(txtTitulo);

        this.Controls.Add(new Label() { Text = "Autor:", Location = new Point(375, 18), AutoSize = true });
        txtAutor = new TextBox() { Text = "Autor", Location = new Point(425, 15), Width = 295 };
        this.Controls.Add(txtAutor);

        this.Controls.Add(new Label() { Text = "Páginas:", Location = new Point(20, 55), AutoSize = true });
        lstPaginas = new ListBox() { Location = new Point(20, 78), Width = 170, Height = 330 };
        lstPaginas.SelectedIndexChanged += LstPaginas_SelectedIndexChanged;
        this.Controls.Add(lstPaginas);

        Button btnAddPag = new Button() { Text = "+ Nova Página", Location = new Point(20, 418), Width = 170, Height = 32, BackColor = Color.FromArgb(39, 174, 96), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
        btnAddPag.Click += BtnAddPag_Click;
        this.Controls.Add(btnAddPag);

        Button btnRemPag = new Button() { Text = "- Remover Página", Location = new Point(20, 456), Width = 170, Height = 32, ForeColor = Color.DarkRed };
        btnRemPag.Click += BtnRemPag_Click;
        this.Controls.Add(btnRemPag);

        this.Controls.Add(new Label() { Text = "Conteúdo da Página:", Location = new Point(210, 55), AutoSize = true });
        txtConteudoPagina = new TextBox()
        {
            Location = new Point(210, 78),
            Width = 510,
            Height = 330,
            Multiline = true,
            ScrollBars = ScrollBars.Vertical,
            Font = new Font("Georgia", 11)
        };
        txtConteudoPagina.TextChanged += TxtConteudoPagina_TextChanged;
        this.Controls.Add(txtConteudoPagina);

        Button btnGuardar = new Button()
        {
            Text = "GUARDAR LIVRO (.book)",
            Location = new Point(210, 418),
            Width = 510,
            Height = 70,
            BackColor = Color.FromArgb(41, 128, 185),
            ForeColor = Color.White,
            Font = new Font(Font, FontStyle.Bold)
        };
        btnGuardar.Click += BtnGuardar_Click;
        this.Controls.Add(btnGuardar);

        paginas.Add("Escreve aqui o início do teu livro...");
        AtualizarListaPaginas(0);
    }

    private void AtualizarListaPaginas(int selecionarIndice)
    {
        lstPaginas.Items.Clear();
        for (int i = 0; i < paginas.Count; i++)
        {
            lstPaginas.Items.Add("Página " + (i + 1));
        }
        if (paginas.Count > 0)
        {
            int idx = Math.Max(0, Math.Min(selecionarIndice, paginas.Count - 1));
            lstPaginas.SelectedIndex = idx;
        }
        else
        {
            paginaAtual = -1;
            txtConteudoPagina.Text = "";
        }
    }

    private void LstPaginas_SelectedIndexChanged(object sender, EventArgs e)
    {
        int idx = lstPaginas.SelectedIndex;
        if (idx >= 0 && idx < paginas.Count)
        {
            paginaAtual = idx;
            txtConteudoPagina.Text = paginas[idx];
        }
    }

    private void TxtConteudoPagina_TextChanged(object sender, EventArgs e)
    {
        if (paginaAtual >= 0 && paginaAtual < paginas.Count)
        {
            paginas[paginaAtual] = txtConteudoPagina.Text;
        }
    }

    private void BtnAddPag_Click(object sender, EventArgs e)
    {
        paginas.Add("");
        AtualizarListaPaginas(paginas.Count - 1);
    }

    private void BtnRemPag_Click(object sender, EventArgs e)
    {
        if (paginaAtual >= 0 && paginaAtual < paginas.Count)
        {
            paginas.RemoveAt(paginaAtual);
            if (paginas.Count == 0) paginas.Add("");
            AtualizarListaPaginas(paginaAtual - 1);
        }
    }

    private void BtnGuardar_Click(object sender, EventArgs e)
    {
        string nomeBase = string.IsNullOrWhiteSpace(txtTitulo.Text) ? "livro" : txtTitulo.Text.Trim();
        foreach (char c in Path.GetInvalidFileNameChars()) nomeBase = nomeBase.Replace(c, '_');

        SaveFileDialog sfd = new SaveFileDialog()
        {
            Filter = "Mini Livro (*.book)|*.book",
            FileName = nomeBase + ".book"
        };

        if (sfd.ShowDialog() == DialogResult.OK)
        {
            using (StreamWriter sw = new StreamWriter(sfd.FileName, false, Encoding.UTF8))
            {
                sw.WriteLine("TITLE:" + (txtTitulo.Text ?? "").Trim());
                sw.WriteLine("AUTHOR:" + (txtAutor.Text ?? "").Trim());
                for (int i = 0; i < paginas.Count; i++)
                {
                    sw.WriteLine("===PAGE===");
                    sw.Write(paginas[i] ?? "");
                    if (!(paginas[i] ?? "").EndsWith("\n")) sw.WriteLine();
                }
            }
            MessageBox.Show("Livro guardado com sucesso!", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);
            this.Close();
        }
    }

    public static void ExecutarLivro(string caminhoFicheiro)
    {
        if (!File.Exists(caminhoFicheiro))
        {
            MessageBox.Show("Ficheiro .book não encontrado: " + caminhoFicheiro, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }

        string titulo = "Mini Livro";
        string autor = "";
        List<string> pags = new List<string>();

        string[] linhas = File.ReadAllLines(caminhoFicheiro, Encoding.UTF8);
        bool emPagina = false;
        StringBuilder sbPag = new StringBuilder();

        for (int i = 0; i < linhas.Length; i++)
        {
            string l = linhas[i].TrimEnd('\r');
            string lTrim = l.Trim();

            if (!emPagina && l.StartsWith("TITLE:"))
            {
                titulo = l.Substring(6).Trim();
            }
            else if (!emPagina && l.StartsWith("AUTHOR:"))
            {
                autor = l.Substring(7).Trim();
            }
            else if (lTrim == "===PAGE===")
            {
                if (emPagina)
                {
                    pags.Add(sbPag.ToString().TrimEnd('\r', '\n'));
                    sbPag.Length = 0;
                }
                emPagina = true;
            }
            else if (emPagina)
            {
                if (sbPag.Length > 0) sbPag.AppendLine();
                sbPag.Append(l);
            }
        }

        if (emPagina)
        {
            pags.Add(sbPag.ToString().TrimEnd('\r', '\n'));
        }

        if (pags.Count == 0)
        {
            string raw = File.ReadAllText(caminhoFicheiro, Encoding.UTF8).Trim();
            pags.Add(string.IsNullOrEmpty(raw) ? "(Livro vazio)" : raw);
        }

        Form frm = new Form()
        {
            Text = titulo + (string.IsNullOrEmpty(autor) ? "" : " — " + autor),
            Size = new Size(720, 540),
            StartPosition = FormStartPosition.CenterScreen,
            BackColor = Color.FromArgb(250, 248, 240)
        };

        Label lblCab = new Label()
        {
            Text = titulo + (string.IsNullOrEmpty(autor) ? "" : "  |  por " + autor),
            Dock = DockStyle.Top,
            Height = 36,
            TextAlign = ContentAlignment.MiddleLeft,
            Padding = new Padding(14, 0, 0, 0),
            Font = new Font("Segoe UI", 11, FontStyle.Bold),
            ForeColor = Color.Black,
            BackColor = Color.FromArgb(235, 232, 222)
        };

        Panel pnlRodape = new Panel()
        {
            Dock = DockStyle.Bottom,
            Height = 48,
            BackColor = Color.FromArgb(235, 232, 222)
        };

        Button btnAnt = new Button() { Text = "< Anterior", Location = new Point(14, 9), Width = 110, Height = 30 };
        Button btnProx = new Button() { Text = "Próxima >", Location = new Point(134, 9), Width = 110, Height = 30 };
        Label lblPag = new Label()
        {
            Location = new Point(265, 14),
            Width = 250,
            Height = 22,
            ForeColor = Color.Black,
            Font = new Font("Segoe UI", 9, FontStyle.Bold)
        };

        pnlRodape.Controls.Add(btnAnt);
        pnlRodape.Controls.Add(btnProx);
        pnlRodape.Controls.Add(lblPag);

        TextBox txtLeitura = new TextBox()
        {
            Dock = DockStyle.Fill,
            Multiline = true,
            ReadOnly = true,
            WordWrap = true,
            ScrollBars = ScrollBars.Vertical,
            Font = new Font("Georgia", 13),
            ForeColor = Color.Black,
            BackColor = Color.White,
            BorderStyle = BorderStyle.FixedSingle
        };

        // Ordem correta para Dock: Fill primeiro, depois Bottom e Top
        frm.Controls.Add(txtLeitura);
        frm.Controls.Add(pnlRodape);
        frm.Controls.Add(lblCab);

        int idxAtual = 0;
        Action render = () => {
            if (idxAtual < 0) idxAtual = 0;
            if (idxAtual >= pags.Count) idxAtual = pags.Count - 1;
            txtLeitura.Text = pags[idxAtual].Replace("\n", Environment.NewLine);
            txtLeitura.SelectionStart = 0;
            txtLeitura.SelectionLength = 0;
            txtLeitura.Invalidate();
            lblPag.Text = "Página " + (idxAtual + 1) + " de " + pags.Count;
            btnAnt.Enabled = idxAtual > 0;
            btnProx.Enabled = idxAtual < pags.Count - 1;
        };

        btnAnt.Click += (s, e) => { idxAtual--; render(); };
        btnProx.Click += (s, e) => { idxAtual++; render(); };

        frm.Load += (s, e) => render();
        Application.Run(frm);
    }
}

// ============================================================================
// SUBSISTEMA DE CRIAÇÃO E EXECUÇÃO DE SERVIDORES DE REDE (TCP, HTTP, TELNET, FTP)
// ============================================================================
public class ServidorConfigForm : Form
{
    private TextBox txtPorta;
    private TextBox txtMensagemOuPath;
    private TextBox txtUser;
    private TextBox txtPass;
    private string tipoServidor;

    private ListBox listaComandosTelnet;
    private TextBox txtCmdInput;
    private TextBox txtTextRespInput;

    public ServidorConfigForm(string tipo)
    {
        tipoServidor = tipo.ToUpper();
        this.Text = "Criador de Servidor " + tipoServidor;
        this.Size = new Size(460, tipoServidor == "TELNET" ? 565 : (tipoServidor == "FTP" ? 440 : 330));
        this.StartPosition = FormStartPosition.CenterScreen;

        this.Controls.Add(new Label() { Text = "Porta do Servidor:", Location = new Point(20, 20), AutoSize = true });

        txtPorta = new TextBox()
        {
            Text = tipoServidor == "HTTP" ? "8080" : (tipoServidor == "FTP" ? "2121" : (tipoServidor == "TELNET" ? "2323" : "8888")),
            Location = new Point(20, 45),
            Width = 400
        };
        this.Controls.Add(txtPorta);

        int posAtualY = 85;

        if (tipoServidor == "FTP")
        {
            this.Controls.Add(new Label() { Text = "Utilizador (USER):", Location = new Point(20, posAtualY), AutoSize = true });
            txtUser = new TextBox() { Text = "admin", Location = new Point(20, posAtualY + 20), Width = 400 };
            this.Controls.Add(txtUser);

            posAtualY += 60;
            this.Controls.Add(new Label() { Text = "Password (PASS):", Location = new Point(20, posAtualY), AutoSize = true });
            txtPass = new TextBox() { Text = "1234", Location = new Point(20, posAtualY + 20), Width = 400 };
            this.Controls.Add(txtPass);

            posAtualY += 60;

            this.Controls.Add(new Label() { Text = "Diretoria Raiz (Path):", Location = new Point(20, posAtualY), AutoSize = true });
            txtMensagemOuPath = new TextBox() { Text = @"C:\Temp", Location = new Point(20, posAtualY + 25), Width = 400, Height = 50, Multiline = true };
            this.Controls.Add(txtMensagemOuPath);
            posAtualY += 90;
        }
        else if (tipoServidor == "TELNET")
        {
            this.Controls.Add(new Label() { Text = "Comandos e Respostas (command --------> text):", Location = new Point(20, posAtualY), AutoSize = true });
            posAtualY += 20;

            listaComandosTelnet = new ListBox() { Location = new Point(20, posAtualY), Width = 400, Height = 110 };
            listaComandosTelnet.Items.Add("help --------> Comandos disponíveis: help, info, sair");
            listaComandosTelnet.Items.Add("info --------> Servidor Telnet Dinâmico em C#");
            listaComandosTelnet.SelectedIndexChanged += (s, e) => {
                if (listaComandosTelnet.SelectedItem != null)
                {
                    string item = listaComandosTelnet.SelectedItem.ToString();
                    string[] partes = item.Split(new string[] { "-------->" }, StringSplitOptions.None);
                    if (partes.Length == 2)
                    {
                        txtCmdInput.Text = partes[0].Trim();
                        txtTextRespInput.Text = partes[1].Trim();
                    }
                }
            };
            this.Controls.Add(listaComandosTelnet);
            posAtualY += 120;

            this.Controls.Add(new Label() { Text = "Command:", Location = new Point(20, posAtualY), AutoSize = true });
            this.Controls.Add(new Label() { Text = "Text de Resposta:", Location = new Point(160, posAtualY), AutoSize = true });
            posAtualY += 20;

            txtCmdInput = new TextBox() { Location = new Point(20, posAtualY), Width = 130 };
            txtTextRespInput = new TextBox() { Location = new Point(160, posAtualY), Width = 260 };
            this.Controls.Add(txtCmdInput);
            this.Controls.Add(txtTextRespInput);
            posAtualY += 35;

            Button btnMais = new Button() { Text = "+ Adicionar", Location = new Point(20, posAtualY), Width = 130, Height = 30, BackColor = Color.FromArgb(39, 174, 96), ForeColor = Color.White, Font = new Font(Font, FontStyle.Bold) };
            Button btnModificar = new Button() { Text = "Modificar Selecionado", Location = new Point(160, posAtualY), Width = 160, Height = 30 };
            Button btnMenos = new Button() { Text = "-", Location = new Point(330, posAtualY), Width = 90, Height = 30, BackColor = Color.FromArgb(192, 57, 43), ForeColor = Color.White, Font = new Font(Font, FontStyle.Bold) };

            btnMais.Click += (s, e) => {
                if (!string.IsNullOrWhiteSpace(txtCmdInput.Text))
                {
                    listaComandosTelnet.Items.Add(txtCmdInput.Text.Trim() + " --------> " + txtTextRespInput.Text.Trim());
                    txtCmdInput.Clear();
                    txtTextRespInput.Clear();
                }
            };

            btnModificar.Click += (s, e) => {
                int idx = listaComandosTelnet.SelectedIndex;
                if (idx >= 0 && !string.IsNullOrWhiteSpace(txtCmdInput.Text))
                {
                    listaComandosTelnet.Items[idx] = txtCmdInput.Text.Trim() + " --------> " + txtTextRespInput.Text.Trim();
                }
            };

            btnMenos.Click += (s, e) => {
                int idx = listaComandosTelnet.SelectedIndex;
                if (idx >= 0)
                {
                    listaComandosTelnet.Items.RemoveAt(idx);
                    txtCmdInput.Clear();
                    txtTextRespInput.Clear();
                }
            };

            this.Controls.Add(btnMais);
            this.Controls.Add(btnModificar);
            this.Controls.Add(btnMenos);
            posAtualY += 50;
        }
        else
        {
            string labelTexto = tipoServidor == "HTTP" ? "HTML de Resposta:" : "Mensagem de Resposta Eco:";
            this.Controls.Add(new Label() { Text = labelTexto, Location = new Point(20, posAtualY), AutoSize = true });
            txtMensagemOuPath = new TextBox() { Text = tipoServidor == "HTTP" ? "<h1>Olá do Servidor HTTP em C#!</h1>" : "Eco Servidor Ativo", Location = new Point(20, posAtualY + 25), Width = 400, Height = 60, Multiline = true };
            this.Controls.Add(txtMensagemOuPath);
            posAtualY += 100;
        }

        Button btnGuardar = new Button() { Text = "GUARDAR CONFIGURAÇÃO (." + tipoServidor.ToLower() + ")", Location = new Point(20, tipoServidor == "TELNET" ? 500 : posAtualY + 10), Width = 400, Height = 45, BackColor = Color.FromArgb(41, 128, 185), ForeColor = Color.White, Font = new Font(Font, FontStyle.Bold) };
        btnGuardar.Click += (s, e) => {
            SaveFileDialog sfd = new SaveFileDialog() { Filter = "Ficheiro de Servidor (*." + tipoServidor.ToLower() + ")|*." + tipoServidor.ToLower(), FileName = "servidor." + tipoServidor.ToLower() };
            if (sfd.ShowDialog() == DialogResult.OK)
            {
                if (tipoServidor == "FTP")
                {
                    File.WriteAllLines(sfd.FileName, new string[] { txtPorta.Text, txtUser != null ? txtUser.Text : "admin", txtPass != null ? txtPass.Text : "1234", txtMensagemOuPath.Text });
                }
                else if (tipoServidor == "TELNET")
                {
                    List<string> linhasFicheiro = new List<string>();
                    linhasFicheiro.Add(txtPorta.Text);
                    foreach (var item in listaComandosTelnet.Items)
                    {
                        linhasFicheiro.Add(item.ToString());
                    }
                    File.WriteAllLines(sfd.FileName, linhasFicheiro.ToArray());
                }
                else
                {
                    File.WriteAllLines(sfd.FileName, new string[] { txtPorta.Text, txtMensagemOuPath.Text });
                }
                MessageBox.Show("Configuração de servidor guardada com sucesso!");
                this.Close();
            }
        };
        this.Controls.Add(btnGuardar);
    }
}

public class ProgramExecutarServidores
{
    public static void ExecutarTCP(string caminho)
    {
        if (!File.Exists(caminho)) return;
        string[] linhas = File.ReadAllLines(caminho);
        int porta = int.Parse(linhas[0]);
        string respostaEco = linhas.Length > 1 ? linhas[1] : "OK";

        TcpListener listener = new TcpListener(IPAddress.Any, porta);
        try
        {
            listener.Start();
            Console.WriteLine("[TCP Server] A escutar na porta " + porta + ". Pressiona Ctrl+C para parar.");

            while (true)
            {
                TcpClient client = listener.AcceptTcpClient();
                NetworkStream stream = client.GetStream();
                byte[] buffer = new byte[1024];
                int bytesRead = stream.Read(buffer, 0, buffer.Length);
                byte[] responseBytes = Encoding.UTF8.GetBytes(respostaEco + "\n");
                stream.Write(responseBytes, 0, responseBytes.Length);
                client.Close();
                Console.WriteLine("[TCP] Pedido processado com sucesso.");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Erro no servidor TCP: " + ex.Message);
        }
        finally
        {
            listener.Stop();
        }
    }

    public static void ExecutarHTTP(string caminho)
    {
        if (!File.Exists(caminho)) return;
        string[] linhas = File.ReadAllLines(caminho);
        string portaStr = linhas[0];
        string htmlResp = linhas.Length > 1 ? string.Join("\n", linhas, 1, linhas.Length - 1) : "<h1>Servidor HTTP</h1>";

        HttpListener listener = new HttpListener();
        listener.Prefixes.Add("http://localhost:" + portaStr + "/");

        try
        {
            listener.Start();
            Console.WriteLine("[HTTP Server] A escutar na porta " + portaStr + ".");
            Console.WriteLine("Acede via browser a http://localhost:" + portaStr);
            Console.WriteLine("Pressiona Ctrl+C para parar o servidor.");

            while (listener.IsListening)
            {
                HttpListenerContext ctx = listener.GetContext();
                byte[] buffer = Encoding.UTF8.GetBytes(htmlResp);
                ctx.Response.ContentLength64 = buffer.Length;
                ctx.Response.OutputStream.Write(buffer, 0, buffer.Length);
                ctx.Response.OutputStream.Close();

                Console.WriteLine("[HTTP] Pedido recebido e respondido.");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Erro no servidor HTTP: " + ex.Message);
        }
        finally
        {
            listener.Stop();
        }
    }

    public static void ExecutarTelnet(string caminho)
    {
        if (!File.Exists(caminho)) return;
        string[] linhas = File.ReadAllLines(caminho);
        int porta = int.Parse(linhas[0]);

        Dictionary<string, string> mapaComandos = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        for (int i = 1; i < linhas.Length; i++)
        {
            string linha = linhas[i];
            if (linha.Contains("-------->"))
            {
                string[] partes = linha.Split(new string[] { "-------->" }, StringSplitOptions.None);
                if (partes.Length == 2)
                {
                    mapaComandos[partes[0].Trim()] = partes[1].Trim();
                }
            }
        }

        TcpListener listener = new TcpListener(IPAddress.Any, porta);
        try
        {
            listener.Start();
            Console.WriteLine("[Telnet Server] Ativo na porta " + porta + ". Pressiona Ctrl+C para parar.");

            while (true)
            {
                TcpClient client = listener.AcceptTcpClient();
                Console.WriteLine("[Telnet] Cliente conectado.");

                using (NetworkStream stream = client.GetStream())
                using (StreamWriter writer = new StreamWriter(stream, Encoding.ASCII) { AutoFlush = true })
                {
                    writer.Write("Bem-vindo ao Servidor Telnet C#\r\nDigite os seus comandos:\r\n> ");

                    StringBuilder sbComando = new StringBuilder();

                    while (client.Connected)
                    {
                        int b = stream.ReadByte();
                        if (b == -1) break;

                        char c = (char)b;

                        if (c == '\r') continue;

                        if (c == '\n')
                        {
                            writer.Write("\r\n");
                            string comando = sbComando.ToString().Trim();
                            sbComando.Clear();

                            if (!string.IsNullOrEmpty(comando))
                            {
                                Console.WriteLine("[Telnet Recebido] " + comando);

                                if (comando.Equals("sair", StringComparison.OrdinalIgnoreCase) || comando.Equals("quit", StringComparison.OrdinalIgnoreCase))
                                {
                                    writer.Write("Adeus!\r\n");
                                    break;
                                }

                                if (mapaComandos.ContainsKey(comando))
                                {
                                    writer.Write(mapaComandos[comando] + "\r\n");
                                }
                                else
                                {
                                    writer.Write("Comando desconhecido. Digite 'help'.\r\n");
                                }
                            }

                            writer.Write("> ");
                        }
                        else if (b == 8 || b == 127)
                        {
                            if (sbComando.Length > 0)
                            {
                                sbComando.Remove(sbComando.Length - 1, 1);
                                writer.Write("\b \b");
                            }
                        }
                        else if (!char.IsControl(c))
                        {
                            sbComando.Append(c);
                            writer.Write(c);
                        }
                    }
                }
                client.Close();
                Console.WriteLine("[Telnet] Conexão fechada.");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Erro no servidor Telnet: " + ex.Message);
        }
        finally
        {
            listener.Stop();
        }
    }

    public static void ExecutarFTP(string caminho)
    {
        if (!File.Exists(caminho)) return;
        string[] linhas = File.ReadAllLines(caminho);
        int porta = int.Parse(linhas[0]);
        string userDefinido = linhas.Length > 1 ? linhas[1] : "admin";
        string passDefinida = linhas.Length > 2 ? linhas[2] : "1234";
        string pastaRaiz = linhas.Length > 3 ? linhas[3] : @"C:\Temp";

        TcpListener listener = new TcpListener(IPAddress.Any, porta);
        try
        {
            listener.Start();
            Console.WriteLine("[FTP Server] Simulador FTP ativo na porta " + porta + " (Raiz: " + pastaRaiz + "). Pressiona Ctrl+C para parar.");

            while (true)
            {
                TcpClient client = listener.AcceptTcpClient();
                Console.WriteLine("[FTP] Cliente conectado.");

                using (NetworkStream stream = client.GetStream())
                {
                    byte[] welcome = Encoding.ASCII.GetBytes("220 Mini FTP Server Ready\r\n");
                    stream.Write(welcome, 0, welcome.Length);

                    byte[] buffer = new byte[1024];
                    bool autenticado = false;

                    while (client.Connected)
                    {
                        int bytesRead = 0;
                        try
                        {
                            if (!stream.DataAvailable && !client.Connected) break;
                            bytesRead = stream.Read(buffer, 0, buffer.Length);
                            if (bytesRead == 0) break;
                        }
                        catch
                        {
                            break;
                        }

                        string comando = Encoding.ASCII.GetString(buffer, 0, bytesRead).Trim();
                        Console.WriteLine("[FTP Recebido] " + comando);

                        string resposta = "500 Comando desconhecido\r\n";
                        if (comando.StartsWith("USER"))
                        {
                            string u = comando.Substring(4).Trim();
                            if (u == userDefinido) resposta = "331 Password required\r\n";
                            else resposta = "530 User not found\r\n";
                        }
                        else if (comando.StartsWith("PASS"))
                        {
                            string p = comando.Substring(4).Trim();
                            if (p == passDefinida) { autenticado = true; resposta = "230 Logged in\r\n"; }
                            else resposta = "530 Invalid password\r\n";
                        }
                        else if (comando.StartsWith("QUIT"))
                        {
                            resposta = "221 Goodbye\r\n";
                        }
                        else if (comando.StartsWith("SYST"))
                        {
                            resposta = "215 UNIX Type: L8\r\n";
                        }
                        else if (comando.StartsWith("PWD"))
                        {
                            resposta = "257 \"/\" is current directory\r\n";
                        }
                        else if (comando.StartsWith("LIST") || comando.StartsWith("NLST"))
                        {
                            if (!autenticado) resposta = "530 Not logged in\r\n";
                            else resposta = "150 Here comes the directory listing\r\n226 Directory send OK\r\n";
                        }

                        byte[] respBytes = Encoding.ASCII.GetBytes(resposta);
                        stream.Write(respBytes, 0, respBytes.Length);

                        if (comando.StartsWith("QUIT")) break;
                    }
                }
                client.Close();
                Console.WriteLine("[FTP] Conexão fechada pelo cliente.");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Erro no servidor FTP: " + ex.Message);
        }
        finally
        {
            listener.Stop();
        }
    }
}

// ============================================================================
// SUBSISTEMA DE GESTÃO E CRIAÇÃO DE INTERFACES GRÁFICAS (.projeto)
// ============================================================================
public class MiniEditorForm : Form
{
    private Panel painelCanvas;
    private ListBox listaControlos;
    private ComboBox comboTipoControlo;
    private TextBox txtTextoControlo;
    private TextBox txtLogicaBlocos;
    private Point ultimaPosicaoClique = new Point(80, 80);
    private Control controloSelecionado;

    private Dictionary<string, string> regrasLogicas = new Dictionary<string, string>();
    private Dictionary<Control, string> dadosOriginaisControlos = new Dictionary<Control, string>();
    private Dictionary<Control, string> regrasControlos = new Dictionary<Control, string>();

    public MiniEditorForm()
    {
        this.Text = "Criador Estilo Game Builder Garage - .NET 4.8";
        this.Size = new Size(1280, 800);
        this.StartPosition = FormStartPosition.CenterScreen;

        Panel painelFerramentas = new Panel() { Dock = DockStyle.Left, Width = 300, BackColor = Color.FromArgb(240, 244, 248) };

        painelFerramentas.Controls.Add(new Label() { Text = "Tipo de Controlo:", Location = new Point(15, 15), AutoSize = true });
        comboTipoControlo = new ComboBox() { Location = new Point(15, 35), Width = 260 };
        comboTipoControlo.Items.AddRange(new object[] { "Botão (Button)", "Texto (Label)", "Caixa de Texto (TextBox)", "Leitor WMP (Vídeo)", "Navegador Web/WebView (Browser)" });
        comboTipoControlo.SelectedIndex = 0;
        painelFerramentas.Controls.Add(comboTipoControlo);

        painelFerramentas.Controls.Add(new Label() { Text = "Texto / URL / Ficheiro:", Location = new Point(15, 75), AutoSize = true });
        txtTextoControlo = new TextBox() { Location = new Point(15, 95), Width = 260, Text = "https://www.google.com" };
        painelFerramentas.Controls.Add(txtTextoControlo);

        Button btnAdicionar = new Button() { Text = "Adicionar ao Canvas", Location = new Point(15, 135), Width = 260, Height = 35, BackColor = Color.FromArgb(39, 174, 96), ForeColor = Color.White, Font = new Font(Font, FontStyle.Bold) };
        btnAdicionar.Click += BtnAdicionar_Click;
        painelFerramentas.Controls.Add(btnAdicionar);

        painelFerramentas.Controls.Add(new Label() { Text = "Programação (Regra/Evento):", Location = new Point(15, 185), AutoSize = true });
        txtLogicaBlocos = new TextBox() { Location = new Point(15, 205), Width = 260, Height = 85, Multiline = true, Text = "AO_DAR_ENTER -> MOSTRAR_MENSAGEM: Olá Mundo!" };
        painelFerramentas.Controls.Add(txtLogicaBlocos);

        painelFerramentas.Controls.Add(new Label() { Text = "Controlos na Janela:", Location = new Point(15, 305), AutoSize = true });
        listaControlos = new ListBox() { Location = new Point(15, 325), Width = 260, Height = 195 };
        painelFerramentas.Controls.Add(listaControlos);

        Button btnRemover = new Button() { Text = "Remover Selecionado", Location = new Point(15, 535), Width = 260, Height = 32, ForeColor = Color.DarkRed };
        btnRemover.Click += BtnRemover_Click;
        painelFerramentas.Controls.Add(btnRemover);

        Button btnGuardar = new Button() { Text = "GUARDAR PROGRAMA (.projeto)", Location = new Point(15, 585), Width = 260, Height = 50, BackColor = Color.FromArgb(211, 84, 0), ForeColor = Color.White, Font = new Font(Font, FontStyle.Bold) };
        btnGuardar.Click += BtnGuardar_Click;
        painelFerramentas.Controls.Add(btnGuardar);

        this.Controls.Add(painelFerramentas);
        painelCanvas = new Panel() { Dock = DockStyle.Fill, BackColor = Color.White, BorderStyle = BorderStyle.Fixed3D };
        painelCanvas.MouseClick += (s, e) => { ultimaPosicaoClique = e.Location; };
        this.Controls.Add(painelCanvas);
    }

    private async void BtnAdicionar_Click(object sender, EventArgs e)
    {
        Control novoCtrl = null;
        string tipo = comboTipoControlo.SelectedItem != null ? comboTipoControlo.SelectedItem.ToString() : "";
        string valorTexto = string.IsNullOrEmpty(txtTextoControlo.Text) ? "Elemento" : txtTextoControlo.Text;
        string regra = txtLogicaBlocos.Text;

        if (tipo.Contains("Button"))
        {
            Button btn = new Button() { Text = valorTexto, Size = new Size(160, 45) };
            btn.Click += (s, ev) => ExecutarLogica(regra, btn);
            novoCtrl = btn;
        }
        else if (tipo.Contains("Label"))
        {
            Label lbl = new Label() { Text = valorTexto, AutoSize = true };
            lbl.Click += (s, ev) => ExecutarLogica(regra, lbl);
            novoCtrl = lbl;
        }
        else if (tipo.Contains("TextBox"))
        {
            TextBox txt = new TextBox() { Text = valorTexto, Size = new Size(200, 30) };
            txt.KeyDown += (s, argsKey) => {
                if (argsKey.KeyCode == Keys.Enter) { argsKey.Handled = true; argsKey.SuppressKeyPress = true; if (regra.Contains("AO_DAR_ENTER")) ExecutarLogica(regra, txt); }
            };
            novoCtrl = txt;
        }
        else if (tipo.Contains("WMP"))
        {
            Panel pV = new Panel() { Size = new Size(350, 260), BackColor = Color.Black };
            if (!string.IsNullOrWhiteSpace(valorTexto) && File.Exists(Path.GetFullPath(valorTexto)))
            {
                WmpHostControl wmp = new WmpHostControl() { Dock = DockStyle.Fill };
                pV.Controls.Add(wmp);
                wmp.HandleCreated += (sWmp, aWmp) => {
                    try { object ocx = wmp.GetOcx(); if (ocx != null) ocx.GetType().InvokeMember("URL", BindingFlags.SetProperty, null, ocx, new object[] { Path.GetFullPath(valorTexto) }); } catch { }
                };
            }
            novoCtrl = pV;
        }
        else if (tipo.Contains("Browser"))
        {
            Microsoft.Web.WebView2.WinForms.WebView2 webView = new Microsoft.Web.WebView2.WinForms.WebView2() { Size = new Size(450, 340) };
            try
            {
                await webView.EnsureCoreWebView2Async();
                if (Uri.IsWellFormedUriString(valorTexto, UriKind.Absolute)) webView.CoreWebView2.Navigate(valorTexto);
                else webView.CoreWebView2.NavigateToString("<html><body><h3>" + valorTexto + "</h3></body></html>");
            }
            catch { }
            novoCtrl = webView;
        }

        if (novoCtrl != null)
        {
            novoCtrl.Location = ultimaPosicaoClique;
            dadosOriginaisControlos[novoCtrl] = valorTexto;
            regrasControlos[novoCtrl] = regra;

            Point mouseOffset = Point.Empty;
            novoCtrl.MouseDown += (s, args) => { if (args.Button == MouseButtons.Left) { mouseOffset = args.Location; controloSelecionado = s as Control; controloSelecionado.BringToFront(); } };
            novoCtrl.MouseMove += (s, args) => { if (args.Button == MouseButtons.Left && controloSelecionado == s) { controloSelecionado.Left += args.X - mouseOffset.X; controloSelecionado.Top += args.Y - mouseOffset.Y; } };

            painelCanvas.Controls.Add(novoCtrl);
            novoCtrl.BringToFront();
            string idUnico = tipo + "_" + listaControlos.Items.Count;
            listaControlos.Items.Add(idUnico + " [" + valorTexto + "]");
            if (!regrasLogicas.ContainsKey(idUnico)) regrasLogicas.Add(idUnico, regra);
        }
    }

    private static void ExecutarLogica(string regra, Control origem = null)
    {
        if (regra.Contains("MOSTRAR_MENSAGEM:")) MessageBox.Show(regra.Substring(regra.IndexOf(":") + 1).Trim(), "Regra Lógica");
        else if (regra.Contains("ABRIRE_URL:")) { try { System.Diagnostics.Process.Start(regra.Substring(regra.IndexOf(":") + 1).Trim()); } catch { } }
        else if (regra.Contains("FECHAR_APLICACAO")) Application.Exit();
    }

    private void BtnGuardar_Click(object sender, EventArgs e)
    {
        SaveFileDialog sfd = new SaveFileDialog() { Filter = "Ficheiro de Interface (*.projeto)|*.projeto", FileName = "interface.projeto" };
        if (sfd.ShowDialog() == DialogResult.OK)
        {
            using (StreamWriter sw = new StreamWriter(sfd.FileName))
            {
                sw.WriteLine("--- CONTROLOS E REGRAS ---");
                foreach (Control c in painelCanvas.Controls)
                {
                    string txtC = c.Text;
                    if (string.IsNullOrWhiteSpace(txtC) && dadosOriginaisControlos.ContainsKey(c)) txtC = dadosOriginaisControlos[c];
                    if (string.IsNullOrWhiteSpace(txtC)) txtC = "Elemento";
                    string nomeTipo = c is Microsoft.Web.WebView2.WinForms.WebView2 ? "WebView2" : c.GetType().Name;
                    string regraC = regrasControlos.ContainsKey(c) ? regrasControlos[c].Replace("\r\n", " ").Replace("\n", " ") : "VAZIO";
                    sw.WriteLine(nomeTipo + "|" + c.Left + "|" + c.Top + "|" + c.Width + "|" + c.Height + "|" + txtC + "|" + regraC);
                }
            }
            MessageBox.Show("Interface guardada com sucesso!");
        }
    }

    private void BtnRemover_Click(object sender, EventArgs e)
    {
        int idx = listaControlos.SelectedIndex;
        if (idx >= 0 && idx < painelCanvas.Controls.Count)
        {
            Control cR = painelCanvas.Controls[idx];
            dadosOriginaisControlos.Remove(cR);
            regrasControlos.Remove(cR);
            painelCanvas.Controls.Remove(cR);
            listaControlos.Items.RemoveAt(idx);
        }
    }

    public static void ExecutarProjeto(string caminhoFicheiro)
    {
        Form frm = new Form() { Text = "Aplicação Executável Gerada", Size = new Size(980, 750), StartPosition = FormStartPosition.CenterScreen };
        Panel pnl = new Panel() { Dock = DockStyle.Fill, BackColor = Color.White };
        frm.Controls.Add(pnl);
        frm.Load += async (s, e) => {
            if (File.Exists(caminhoFicheiro))
            {
                foreach (string linha in File.ReadAllLines(caminhoFicheiro))
                {
                    if (linha.Contains("|") && !linha.StartsWith("---"))
                    {
                        string[] p = linha.Split('|');
                        Control c = null;
                        if (p[0] == "Button") { Button b = new Button() { Text = p[5] }; b.Click += (senderEv, ev) => ExecutarLogica(p[6], b); c = b; }
                        else if (p[0] == "Label") { Label l = new Label() { Text = p[5], AutoSize = true }; l.Click += (senderEv, ev) => ExecutarLogica(p[6], l); c = l; }
                        else if (p[0] == "TextBox") { TextBox t = new TextBox() { Text = p[5] }; t.KeyDown += (senderEv, argsKey) => { if (argsKey.KeyCode == Keys.Enter) { argsKey.Handled = true; argsKey.SuppressKeyPress = true; if (p[6].Contains("AO_DAR_ENTER")) ExecutarLogica(p[6], t); } }; c = t; }
                        else if (p[0] == "WebView2") { Microsoft.Web.WebView2.WinForms.WebView2 w = new Microsoft.Web.WebView2.WinForms.WebView2(); try { await w.EnsureCoreWebView2Async(); if (Uri.IsWellFormedUriString(p[5], UriKind.Absolute)) w.CoreWebView2.Navigate(p[5]); else w.CoreWebView2.NavigateToString("<html><body><h3>" + p[5] + "</h3></body></html>"); } catch { } c = w; }

                        if (c != null) { c.Location = new Point(int.Parse(p[1], CultureInfo.InvariantCulture), int.Parse(p[2], CultureInfo.InvariantCulture)); c.Size = new Size(int.Parse(p[3], CultureInfo.InvariantCulture), int.Parse(p[4], CultureInfo.InvariantCulture)); pnl.Controls.Add(c); }
                    }
                }
            }
        };
        Application.Run(frm);
    }
}

// ============================================================================
// SUBSISTEMA DE NOTIFICAÇÕES TRAY (.notif)
// ============================================================================
public class MiniNotifEditorForm : Form
{
    private TextBox t1, t2, t3;
    public MiniNotifEditorForm()
    {
        this.Text = "Criador de Notificações"; this.Size = new Size(480, 440); this.StartPosition = FormStartPosition.CenterScreen;
        this.Controls.Add(new Label() { Text = "Título:", Location = new Point(20, 20), AutoSize = true });
        t1 = new TextBox() { Text = "Alerta", Location = new Point(20, 45), Width = 410 }; this.Controls.Add(t1);
        this.Controls.Add(new Label() { Text = "Mensagem:", Location = new Point(20, 85), AutoSize = true });
        t2 = new TextBox() { Text = "Mensagem de teste", Location = new Point(20, 110), Width = 410, Height = 90, Multiline = true }; this.Controls.Add(t2);
        this.Controls.Add(new Label() { Text = "Botões (|):", Location = new Point(20, 220), AutoSize = true });
        t3 = new TextBox() { Text = "OK|Fechar", Location = new Point(20, 245), Width = 410 }; this.Controls.Add(t3);
        Button b = new Button() { Text = "GUARDAR (.notif)", Location = new Point(20, 310), Width = 410, Height = 50, BackColor = Color.FromArgb(41, 128, 185), ForeColor = Color.White, Font = new Font(Font, FontStyle.Bold) };
        b.Click += (s, e) => {
            SaveFileDialog sfd = new SaveFileDialog() { Filter = "Ficheiro Notificação (*.notif)|*.notif", FileName = "alerta.notif" };
            if (sfd.ShowDialog() == DialogResult.OK) { File.WriteAllLines(sfd.FileName, new string[] { t1.Text, t2.Text, t3.Text }); MessageBox.Show("Guardado!"); this.Close(); }
        };
        this.Controls.Add(b);
    }
}

public class ProgramExecutarNotificacao
{
    public static void ExecutarNotificacao(string caminho)
    {
        if (!File.Exists(caminho)) return;
        string[] l = File.ReadAllLines(caminho);
        if (l.Length < 3) return;
        NotifyIcon n = new NotifyIcon() { Icon = SystemIcons.Information, Visible = true };
        ContextMenuStrip m = new ContextMenuStrip();
        foreach (string btn in l[2].Split('|')) m.Items.Add(btn.Trim(), null, (s, e) => { MessageBox.Show("Clicado: " + btn); n.Visible = false; Application.Exit(); });
        n.ContextMenuStrip = m; n.ShowBalloonTip(5000, l[0], l[1], ToolTipIcon.Info);
        Application.Run();
    }
}

// ============================================================================
// ESTÚDIO DE CRIAÇÃO E TREINO INTERATIVO DE IA (.ia)
// ============================================================================
public class MiniIATreinamentoForm : Form
{
    private ConversationalGenerativeAI aiEngine;
    private TextBox txtLog;
    private TextBox txtInput;

    public MiniIATreinamentoForm()
    {
        this.Text = "Laboratório de Treino e Criação de Modelo (.ia)";
        this.Size = new Size(820, 600);
        this.StartPosition = FormStartPosition.CenterScreen;

        aiEngine = new ConversationalGenerativeAI(5000, 0.01);

        Panel pnlBotao = new Panel() { Dock = DockStyle.Bottom, Height = 100, BackColor = Color.FromArgb(240, 244, 248) };
        this.Controls.Add(pnlBotao);

        txtLog = new TextBox()
        {
            Dock = DockStyle.Fill,
            Multiline = true,
            ReadOnly = true,
            Text = "[Estúdio de Treino Neural Iniciado]\r\n" +
                   "Instruções:\r\n" +
                   " - Usa '=' para regras diretas (ex: doct = da o codigo todo)\r\n" +
                   " - Usa 'createsign' para significados múltiplos (ex: createsign a = aprender)\r\n\r\n" +
                   "IA: Olá criador! Estou pronta para treinar contigo.\r\n\r\n"
        };
        this.Controls.Add(txtLog);

        txtInput = new TextBox() { Location = new Point(12, 14), Width = 480 };
        pnlBotao.Controls.Add(txtInput);

        Button btnEnviar = new Button() { Text = "Conversar", Location = new Point(500, 12), Width = 95, Height = 28 };
        pnlBotao.Controls.Add(btnEnviar);

        Button btnCerto = new Button() { Text = "Certo ✓", Location = new Point(605, 12), Width = 90, Height = 28, BackColor = Color.FromArgb(39, 174, 96), ForeColor = Color.White };
        pnlBotao.Controls.Add(btnCerto);

        Button btnErrado = new Button() { Text = "Errado ✗", Location = new Point(700, 12), Width = 95, Height = 28, BackColor = Color.FromArgb(192, 57, 43), ForeColor = Color.White };
        pnlBotao.Controls.Add(btnErrado);

        Button btnGuardarModelo = new Button() { Text = "GUARDAR MODELO TREINADO (.ia)", Location = new Point(12, 50), Width = 783, Height = 38, BackColor = Color.FromArgb(108, 52, 131), ForeColor = Color.White, Font = new Font(Font, FontStyle.Bold) };
        pnlBotao.Controls.Add(btnGuardarModelo);

        btnEnviar.Click += (s, e) => {
            string texto = txtInput.Text.Trim();
            if (!string.IsNullOrEmpty(texto))
            {
                txtLog.AppendText("Criador: " + texto + "\r\n");
                string resp = aiEngine.GerarResposta(texto);
                txtLog.AppendText("IA: " + resp + "\r\n\r\n");
                txtInput.Clear();
                txtLog.SelectionStart = txtLog.Text.Length;
                txtLog.ScrollToCaret();
            }
        };

        txtInput.KeyDown += (s, e) => { if (e.KeyCode == Keys.Enter) { e.Handled = true; e.SuppressKeyPress = true; btnEnviar.PerformClick(); } };

        btnCerto.Click += (s, e) => {
            string feedbackMsg = aiEngine.RegistarFeedback(true);
            txtLog.AppendText("[Sistema RLHF]: " + feedbackMsg + "\r\n\r\n");
        };

        btnErrado.Click += (s, e) => {
            string feedbackMsg = aiEngine.RegistarFeedback(false);
            txtLog.AppendText("[Sistema RLHF]: " + feedbackMsg + "\r\n\r\n");
        };

        btnGuardarModelo.Click += (s, e) => {
            SaveFileDialog sfd = new SaveFileDialog() { Filter = "Ficheiro de IA Conversacional (*.ia)|*.ia", FileName = "modelo_treinado.ia" };
            if (sfd.ShowDialog() == DialogResult.OK)
            {
                aiEngine.ExportarModelo(sfd.FileName);
                MessageBox.Show("Modelo treinado e guardado com sucesso!");
                this.Close();
            }
        };
    }
}

// ============================================================================
// SUBSISTEMA DE CRIAÇÃO E CONFIGURAÇÃO DE CONEXÕES DE REDE (.conn)
// ============================================================================
public class ConnectionConfigForm : Form
{
    private ComboBox comboTipo;
    private TextBox txtHostOrIp;
    private TextBox txtPorta;
    private TextBox txtExtraPayload;

    public ConnectionConfigForm()
    {
        this.Text = "Criador de Conexão de Rede (.conn)";
        this.Size = new Size(460, 420);
        this.StartPosition = FormStartPosition.CenterScreen;
        this.BackColor = Color.FromArgb(35, 35, 45);
        this.ForeColor = Color.White;

        this.Controls.Add(new Label() { Text = "Tipo de Conexão:", Location = new Point(20, 20), AutoSize = true });
        comboTipo = new ComboBox() { Location = new Point(20, 45), Width = 400 };
        comboTipo.Items.AddRange(new object[] { "TCP", "FTP", "HTTP" });
        comboTipo.SelectedIndex = 0;
        this.Controls.Add(comboTipo);

        this.Controls.Add(new Label() { Text = "Host ou URL (ex: 127.0.0.1 ou http://localhost:8080):", Location = new Point(20, 85), AutoSize = true });
        txtHostOrIp = new TextBox() { Text = "127.0.0.1", Location = new Point(20, 110), Width = 400 };
        this.Controls.Add(txtHostOrIp);

        this.Controls.Add(new Label() { Text = "Porta:", Location = new Point(20, 150), AutoSize = true });
        txtPorta = new TextBox() { Text = "8080", Location = new Point(20, 175), Width = 400 };
        this.Controls.Add(txtPorta);

        this.Controls.Add(new Label() { Text = "Mensagem Envio (TCP) / User (FTP) / Extra:", Location = new Point(20, 215), AutoSize = true });
        txtExtraPayload = new TextBox() { Text = "Olá Servidor", Location = new Point(20, 240), Width = 400, Height = 50, Multiline = true };
        this.Controls.Add(txtExtraPayload);

        Button btnGuardar = new Button() { Text = "GUARDAR CONEXÃO (.conn)", Location = new Point(20, 310), Width = 400, Height = 45, BackColor = Color.FromArgb(41, 128, 185), ForeColor = Color.White, Font = new Font(Font, FontStyle.Bold) };
        btnGuardar.Click += (s, e) => {
            SaveFileDialog sfd = new SaveFileDialog() { Filter = "Ficheiro de Conexão (*.conn)|*.conn", FileName = "conexao.conn" };
            if (sfd.ShowDialog() == DialogResult.OK)
            {
                string tipoSelecionado = comboTipo.SelectedItem != null ? comboTipo.SelectedItem.ToString() : "TCP";
                File.WriteAllLines(sfd.FileName, new string[] {
                    tipoSelecionado,
                    txtHostOrIp.Text.Trim(),
                    txtPorta.Text.Trim(),
                    txtExtraPayload.Text.Trim()
                });
                MessageBox.Show("Conexão guardada com sucesso!");
                this.Close();
            }
        };
        this.Controls.Add(btnGuardar);
    }

    public static void ExecutarConexao(string caminhoFicheiro)
    {
        if (!File.Exists(caminhoFicheiro))
        {
            MessageBox.Show("Ficheiro .conn não encontrado.");
            return;
        }

        string[] linhas = File.ReadAllLines(caminhoFicheiro);
        if (linhas.Length < 3) return;

        string tipo = linhas[0].ToUpper();
        string host = linhas[1];
        int porta = int.Parse(linhas[2]);
        string payload = linhas.Length > 3 ? linhas[3] : "";

        if (tipo == "TCP")
        {
            try
            {
                TcpClient client = new TcpClient(host, porta);
                NetworkStream stream = client.GetStream();
                byte[] data = Encoding.UTF8.GetBytes(payload + "\n");
                stream.Write(data, 0, data.Length);

                byte[] buffer = new byte[1024];
                int bytesRead = stream.Read(buffer, 0, buffer.Length);
                string resposta = Encoding.UTF8.GetString(buffer, 0, bytesRead);
                client.Close();

                MessageBox.Show("Resposta TCP Recebida:\n\n" + resposta, "Cliente TCP Operacional");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro na conexão TCP: " + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        else if (tipo == "FTP")
        {
            Form frmFtp = new Form() { Text = "Explorador FTP - " + host + ":" + porta, Size = new Size(550, 400), StartPosition = FormStartPosition.CenterScreen };
            ListBox lstFtp = new ListBox() { Dock = DockStyle.Fill };
            frmFtp.Controls.Add(lstFtp);

            try
            {
                FtpWebRequest request = (FtpWebRequest)WebRequest.Create("ftp://" + host + ":" + porta + "/");
                request.Method = WebRequestMethods.Ftp.ListDirectory;
                request.Credentials = new NetworkCredential(payload, "1234");

                using (FtpWebResponse response = (FtpWebResponse)request.GetResponse())
                using (StreamReader reader = new StreamReader(response.GetResponseStream()))
                {
                    string line = reader.ReadLine();
                    while (line != null)
                    {
                        lstFtp.Items.Add(line);
                        line = reader.ReadLine();
                    }
                }
            }
            catch (Exception ex)
            {
                lstFtp.Items.Add("[Simulação/Erro FTP]: " + ex.Message);
                lstFtp.Items.Add("diretoria_raiz/");
                lstFtp.Items.Add("config.txt");
                lstFtp.Items.Add("dados.dat");
            }
            Application.Run(frmFtp);
        }
        else if (tipo == "HTTP")
        {
            Form frmHttp = new Form() { ShowInTaskbar = false, WindowState = FormWindowState.Minimized, Size = new Size(100, 100) };
            WebBrowser browser = new WebBrowser();
            frmHttp.Controls.Add(browser);

            browser.DocumentCompleted += (s, e) => {
                try
                {
                    string htmlSource = browser.DocumentText;
                    frmHttp.Close();
                    MessageBox.Show("Código Fonte do Servidor HTTP (" + host + ":" + porta + "):\n\n" + (htmlSource.Length > 500 ? htmlSource.Substring(0, 500) + "..." : htmlSource), "Fonte HTTP Recolhido");
                }
                catch { frmHttp.Close(); }
            };

            string urlDestino = host.StartsWith("http") ? host : ("http://" + host + ":" + porta + "/");
            frmHttp.Load += (s, e) => browser.Navigate(urlDestino);
            Application.Run(frmHttp);
        }
    }
}

// ============================================================================
// ORQUESTRADOR PRINCIPAL DO CREATE.EXE (CLI)
// ============================================================================
public class ProgramMainExecutor
{
    public static void ExecutarIA(string caminhoFicheiro)
    {
        if (!File.Exists(caminhoFicheiro))
        {
            MessageBox.Show("Ficheiro .ia não encontrado.");
            return;
        }

        ConversationalGenerativeAI aiChat = ConversationalGenerativeAI.ImportarModelo(caminhoFicheiro);

        Form frmIA = new Form() { Text = "Chat com Modelo Treinado (.ia)", Size = new Size(720, 550), StartPosition = FormStartPosition.CenterScreen };
        TextBox txtLog = new TextBox() { Dock = DockStyle.Fill, Multiline = true, ReadOnly = true, Text = "[Modelo .ia carregado e operacional!]\r\n\r\nIA: Olá! Estou pronta para conversar.\r\n\r\n" };
        frmIA.Controls.Add(txtLog);

        Panel pnlBot = new Panel() { Dock = DockStyle.Bottom, Height = 55 };
        frmIA.Controls.Add(pnlBot);

        TextBox txtInput = new TextBox() { Location = new Point(12, 14), Width = 560 };
        pnlBot.Controls.Add(txtInput);
        Button btnEnviar = new Button() { Text = "Falar", Location = new Point(585, 12), Width = 105, Height = 30 };
        pnlBot.Controls.Add(btnEnviar);

        btnEnviar.Click += (s, e) => {
            string texto = txtInput.Text.Trim();
            if (!string.IsNullOrEmpty(texto))
            {
                txtLog.AppendText("Utilizador: " + texto + "\r\n");
                string resposta = aiChat.GerarResposta(texto);
                txtLog.AppendText("IA: " + resposta + "\r\n\r\n");
                txtInput.Clear();
                txtLog.SelectionStart = txtLog.Text.Length;
                txtLog.ScrollToCaret();
            }
        };

        txtInput.KeyDown += (s, e) => { if (e.KeyCode == Keys.Enter) { e.Handled = true; e.SuppressKeyPress = true; btnEnviar.PerformClick(); } };
        Application.Run(frmIA);
    }

    [STAThread]
    public static void Main(string[] args)
    {
        Application.EnableVisualStyles();
        Application.SetCompatibleTextRenderingDefault(false);

        if (args.Length >= 2 && args[0].ToLower() == "new")
        {
            string tipo = args[1].ToLower();
            if (tipo == "interface") Application.Run(new MiniEditorForm());
            else if (tipo == "notif") Application.Run(new MiniNotifEditorForm());
            else if (tipo == "ia") Application.Run(new MiniIATreinamentoForm());
            else if (tipo == "char") Application.Run(new EudcCharEditorForm());
            else if (tipo == "book") Application.Run(new MiniBookEditorForm());
            else if (tipo == "connection") Application.Run(new ConnectionConfigForm());
            else if (tipo == "tcp" || tipo == "http" || tipo == "telnet" || tipo == "ftp") Application.Run(new ServidorConfigForm(tipo));
            else MessageBox.Show("Tipo desconhecido para 'new'.");
        }
        else if (args.Length >= 4 && args[1].ToLower() == "based" && args[2].ToLower() == "on")
        {
            string tipo = args[0].ToLower();
            string ficheiro = args[3];

            if (tipo == "interface") MiniEditorForm.ExecutarProjeto(ficheiro);
            else if (tipo == "notif" || tipo == "notific") ProgramExecutarNotificacao.ExecutarNotificacao(ficheiro);
            else if (tipo == "ia") ExecutarIA(ficheiro);
            else if (tipo == "char") EudcCharEditorForm.ExecutarCaractere(ficheiro);
            else if (tipo == "book") MiniBookEditorForm.ExecutarLivro(ficheiro);
            else if (tipo == "connection") ConnectionConfigForm.ExecutarConexao(ficheiro);
            else if (tipo == "tcp") ProgramExecutarServidores.ExecutarTCP(ficheiro);
            else if (tipo == "http") ProgramExecutarServidores.ExecutarHTTP(ficheiro);
            else if (tipo == "telnet") ProgramExecutarServidores.ExecutarTelnet(ficheiro);
            else if (tipo == "ftp") ProgramExecutarServidores.ExecutarFTP(ficheiro);
            else MessageBox.Show("Tipo desconhecido para execução baseada em ficheiro.");
        }
        else
        {
            MessageBox.Show("Comandos Disponíveis do Create.exe:\n\n" +
                "1. Criar novo:\n" +
                "   - create.exe new interface\n" +
                "   - create.exe new notif\n" +
                "   - create.exe new ia\n" +
                "   - create.exe new char\n" +
                "   - create.exe new book\n" +
                "   - create.exe new connection\n" +
                "   - create.exe new tcp / http / telnet / ftp\n\n" +
                "2. Executar/Baseado em ficheiro:\n" +
                "   - create.exe interface based on <ficheiro.projeto>\n" +
                "   - create.exe notif based on <ficheiro.notif>\n" +
                "   - create.exe ia based on <ficheiro.ia>\n" +
                "   - create.exe char based on <ficheiro.char>\n" +
                "   - create.exe book based on <ficheiro.book>\n" +
                "   - create.exe connection based on <ficheiro.conn>\n" +
                "   - create.exe telnet based on <ficheiro.telnet>", "Ajuda - Create.exe");
        }
    }
}