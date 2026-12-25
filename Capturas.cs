// Capturas: barra siempre encima que guarda la pantalla con un clic o una tecla. Creado por Sax. PolyForm Noncommercial 1.0.0.
using System; using System.Collections.Generic; using System.Drawing; using System.Drawing.Imaging; using System.IO;
using System.Runtime.InteropServices; using System.Threading; using System.Windows.Forms; using Microsoft.Win32;

[assembly: System.Reflection.AssemblyTitle("Capturas")] [assembly: System.Reflection.AssemblyProduct("Capturas")] [assembly: System.Reflection.AssemblyCompany("Sax")] [assembly: System.Reflection.AssemblyVersion("1.3.0.0")]

public class Capturas : Form {
    [DllImport("user32.dll")] static extern bool SetWindowDisplayAffinity(IntPtr h, uint a);
    [DllImport("user32.dll")] static extern short GetAsyncKeyState(int k);
    [DllImport("user32.dll")] static extern bool SetForegroundWindow(IntPtr h);
    [DllImport("user32.dll")] static extern IntPtr GetForegroundWindow();
    delegate IntPtr Gancho(int n, IntPtr que, IntPtr dato);
    [DllImport("user32.dll")] static extern IntPtr SetWindowsHookEx(int tipo, Gancho g, IntPtr mod, uint hilo);
    [DllImport("user32.dll")] static extern bool UnhookWindowsHookEx(IntPtr g);
    [DllImport("user32.dll")] static extern IntPtr CallNextHookEx(IntPtr g, int n, IntPtr que, IntPtr dato);
    [DllImport("kernel32.dll", CharSet = CharSet.Unicode)] static extern IntPtr GetModuleHandle(string s);
    [DllImport("kernel32.dll")] static extern uint GetCurrentThreadId();
    [DllImport("user32.dll")] static extern int GetMessage(out Message m, IntPtr h, uint a, uint b);
    [DllImport("user32.dll")] static extern bool PostThreadMessage(uint hilo, int m, IntPtr a, IntPtr b);
    [DllImport("user32.dll")] static extern bool SetProcessDPIAware();
    [DllImport("user32.dll")] static extern bool SetProcessDpiAwarenessContext(IntPtr c);
    [DllImport("user32.dll")] static extern bool RegisterHotKey(IntPtr h, int id, uint mod, uint tecla);
    [DllImport("user32.dll")] static extern bool UnregisterHotKey(IntPtr h, int id);
    [DllImport("user32.dll", CharSet = CharSet.Unicode)] static extern int RegisterWindowMessage(string s);
    [DllImport("user32.dll")] static extern bool PostMessage(IntPtr h, int m, IntPtr a, IntPtr b);
    static readonly int Volver = RegisterWindowMessage("Capturas de Sax: mostrar");
    public static string Ajustes = Path.Combine(Path.GetDirectoryName(typeof(Capturas).Assembly.Location), "atajo.txt");
    public Keys Atajo = Keys.Control | Keys.Alt | Keys.S; public bool AtajoListo; public NotifyIcon Icono; public ContextMenuStrip MCamara, MCarpeta; ToolStripMenuItem mAtajo, cAtajo; IntPtr previa, mio, gancho; Gancho oir; Thread oido; uint idOido; volatile bool comida, eligiendo; ToolTip ayuda;
    public static string Carpeta = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyPictures), "Capturas"), Anterior = ""; static string DondeCarpeta { get { return Path.Combine(Path.GetDirectoryName(Ajustes), "carpeta.txt"); } }
    public Button Tomar, Abrir, Guardar, Cerrar; public int Hechas; public bool Oculta;
    readonly System.Windows.Forms.Timer aviso = new System.Windows.Forms.Timer(); Font simbolos; System.Drawing.Drawing2D.GraphicsPath borde; public string Estado = "listo";
    readonly object turno = new object(); int pendientes; Point agarre;
    static readonly Color Azul = Color.FromArgb(47, 93, 140), Rojo = Color.FromArgb(163, 58, 75); public static readonly Color Verde = Color.FromArgb(46, 125, 90);

    // Idioma y modo: se cambian en los menus y quedan en aspecto.txt. La primera vez, el idioma de Windows y modo noche.
    public static bool En = System.Globalization.CultureInfo.CurrentUICulture.TwoLetterISOLanguageName != "es", Dia; public static Color Fondo, Gris, Tinta, Filo, Puntos, Suave;
    static string DondeAspecto { get { return Path.Combine(Path.GetDirectoryName(Ajustes), "aspecto.txt"); } }
    readonly List<Action> textos = new List<Action>();
    static string T(string es, string en) { return En ? en : es; }
    ToolStripMenuItem Op(ContextMenuStrip m, string es, string en, Action a) { var i = new ToolStripMenuItem("", null, (s, v) => a()); m.Items.Add(i); textos.Add(() => i.Text = T(es, en)); return i; }
    void Aspecto(ContextMenuStrip m) { var i = Op(m, "", "", Modo); textos.Add(() => i.Text = Dia ? T("Modo noche", "Night mode") : T("Modo día", "Day mode")); Op(m, "English", "Español", Idioma);
        var w = Op(m, "", "", () => { try { Arrancar(!Arranca()); } catch (Exception ex) { Fallo(ex.Message); } Textos(); }); textos.Add(() => w.Text = T("Arrancar con Windows: ", "Start with Windows: ") + (Arranca() ? T("sí", "on") : T("no", "off"))); m.Opening += (s, v) => Textos(); }
    // Arrancar con Windows: solo para este usuario, sin permisos de administrador. Respeta si se desactivo en el Administrador de tareas.
    public static string Registro = "Capturas"; const string Inicio = @"Software\Microsoft\Windows\CurrentVersion\Run", Permiso = @"Software\Microsoft\Windows\CurrentVersion\Explorer\StartupApproved\Run";
    static string Orden { get { return "\"" + typeof(Capturas).Assembly.Location + "\" --inicio"; } }
    public static bool Arranca() {
        using (var r = Registry.CurrentUser.OpenSubKey(Inicio)) if (r == null || !string.Equals(r.GetValue(Registro) as string, Orden, StringComparison.OrdinalIgnoreCase)) return false;
        using (var r = Registry.CurrentUser.OpenSubKey(Permiso)) { var b = r == null ? null : r.GetValue(Registro) as byte[]; return b == null || b.Length == 0 || (b[0] & 1) == 0; }
    }
    public static void Arrancar(bool si) {
        using (var r = Registry.CurrentUser.CreateSubKey(Inicio)) if (si) r.SetValue(Registro, Orden); else r.DeleteValue(Registro, false);
        using (var r = Registry.CurrentUser.OpenSubKey(Permiso, true)) if (r != null) r.DeleteValue(Registro, false);
    }
    public void Idioma() { En = !En; Textos(); Recordar(); }
    public void Modo() { Dia = !Dia; Pintar(); Textos(); Recordar(); }
    void Recordar() { try { File.WriteAllText(DondeAspecto, (En ? "en" : "es") + (Dia ? " dia" : " noche")); } catch (Exception ex) { Fallo(ex.Message); } }
    static void Colores() {
        Fondo = Dia ? Color.FromArgb(246, 247, 250) : Color.FromArgb(17, 20, 27); Gris = Dia ? Color.FromArgb(222, 227, 235) : Color.FromArgb(34, 39, 50); Tinta = Dia ? Color.FromArgb(28, 34, 45) : Color.White;
        Filo = Dia ? Color.FromArgb(176, 184, 198) : Fondo; Suave = Dia ? Color.FromArgb(88, 97, 113) : Color.FromArgb(158, 168, 186); Puntos = Dia ? Color.FromArgb(140, 150, 166) : Color.FromArgb(90, 100, 120);
    }
    void Pintar() {
        Colores(); BackColor = Guardar.BackColor = Cerrar.BackColor = Fondo; Abrir.BackColor = Gris; Abrir.ForeColor = Guardar.ForeColor = Cerrar.ForeColor = Tinta; Invalidate();
        foreach (var m in new[] { MCamara, MCarpeta, Icono.ContextMenuStrip }) { m.Renderer = new Menus(); m.BackColor = Fondo; m.ForeColor = Tinta; }
    }
    void Textos() {
        foreach (var f in textos) f(); TextoAtajo(); Contador();
        Tomar.AccessibleName = T("Capturar", "Capture"); Abrir.AccessibleName = T("Ver la carpeta", "Open the folder"); Guardar.AccessibleName = T("Minimizar junto al reloj", "Minimize to the notification area"); Cerrar.AccessibleName = T("Cerrar", "Close");
        ayuda.SetToolTip(Tomar, T("Guarda la pantalla ahora. Clic derecho: ajustes", "Save the screen now. Right-click: settings")); ayuda.SetToolTip(Abrir, Carpeta + T("\nClic derecho: cambiarla", "\nRight-click: change it"));
        ayuda.SetToolTip(Guardar, T("Dejarla junto al reloj", "Keep it next to the clock")); ayuda.SetToolTip(Cerrar, T("Cerrar del todo", "Close completely"));
    }
    void TextoAtajo() { cAtajo.Text = mAtajo.Text = AtajoListo ? T("Cambiar atajo (", "Change shortcut (") + Nombre(Atajo) + ")…" : T("Elegir atajo…", "Choose a shortcut…"); }
    void Contador() { Icono.Text = Hechas == 0 ? "Capturas" : "Capturas · " + Hechas + T(" guardadas", " saved"); }

    public Capturas() {
        try { if (File.Exists(DondeAspecto)) { var g = File.ReadAllText(DondeAspecto); En = g.StartsWith("en"); Dia = g.Contains("dia"); } } catch (IOException) { } Colores();
        Text = "Capturas"; FormBorderStyle = FormBorderStyle.None; TopMost = true; BackColor = Fondo; StartPosition = FormStartPosition.Manual;
        AutoScaleMode = AutoScaleMode.None; Font = new Font("Segoe UI", 9.5f); float e; using (var g = Graphics.FromHwnd(IntPtr.Zero)) e = g.DpiX / 96f;
        int x = (int)(13 * e), y = (int)(3 * e), alto = (int)(26 * e); simbolos = new Font("Segoe MDL2 Assets", 10.5f);
        Tomar = Boton("", ref x, y, 58, alto, e, Azul); Abrir = Boton("\uE838", ref x, y, 30, alto, e, Gris); Guardar = Boton("\uE921", ref x, y, 24, alto, e, Fondo); Cerrar = Boton("\uE8BB", ref x, y, 24, alto, e, Fondo);
        Abrir.Font = simbolos; Guardar.Font = Cerrar.Font = new Font("Segoe MDL2 Assets", 7f); Tomar.Paint += PintarTomar;
        ClientSize = new Size(x, alto + 2 * y); var a = Screen.PrimaryScreen.WorkingArea; Location = new Point(a.Right - Width - 16, a.Bottom - Height - 16);
        using (var f = new System.Drawing.Drawing2D.GraphicsPath()) { int q = (int)(10 * e); f.AddArc(0, 0, q, q, 180, 90); f.AddArc(Width - q, 0, q, q, 270, 90); f.AddArc(Width - q, Height - q, q, q, 0, 90); f.AddArc(0, Height - q, q, q, 90, 90); f.CloseFigure(); Region = new Region(f); borde = (System.Drawing.Drawing2D.GraphicsPath)f.Clone(); }
        try { if (File.Exists(DondeCarpeta)) { var f = File.ReadAllLines(DondeCarpeta); if (f.Length > 0 && f[0].Trim() != "") Carpeta = f[0].Trim(); if (f.Length > 1) Anterior = f[1].Trim(); } } catch (IOException) { }
        ayuda = new ToolTip();
        Tomar.Click += (s, v) => Capturar(Screen.FromControl(this));
        Abrir.Click += (s, v) => VerCarpeta(); Cerrar.Click += (s, v) => Close(); Guardar.Click += (s, v) => Esconder();
        var menu = new ContextMenuStrip { ShowImageMargin = false }; Op(menu, "Abrir", "Open", Mostrar).Font = new Font(Font, FontStyle.Bold); Op(menu, "Capturar ahora", "Capture now", () => Luego(() => Capturar(Screen.FromPoint(Cursor.Position))));
        menu.Items.Add(new ToolStripSeparator()); Op(menu, "Ver la carpeta", "Open the folder", VerCarpeta); Op(menu, "Elegir otra carpeta…", "Choose another folder…", OtraCarpeta); mAtajo = Op(menu, "", "", Elegir); Aspecto(menu);
        menu.Items.Add(new ToolStripSeparator()); Op(menu, "Cerrar", "Close", Close);
        // Clic derecho en la camara: ajustes. En la carpeta: donde se guarda.
        MCamara = new ContextMenuStrip { ShowImageMargin = false }; cAtajo = Op(MCamara, "", "", Elegir); Op(MCamara, "Cambiar carpeta…", "Change folder…", OtraCarpeta); Op(MCamara, "Poner el contador a cero", "Reset the counter", () => { Hechas = 0; Contador(); Tomar.Invalidate(); });
        MCamara.Items.Add(new ToolStripSeparator()); Aspecto(MCamara); MCamara.Items.Add(new ToolStripSeparator()); Op(MCamara, "Minimizar junto al reloj", "Minimize to the notification area", Esconder); Op(MCamara, "Cerrar", "Close", Close);
        MCarpeta = new ContextMenuStrip { ShowItemToolTips = true, ShowImageMargin = false }; var ruta = new ToolStripMenuItem { Enabled = false }; MCarpeta.Items.Add(ruta); MCarpeta.Items.Add(new ToolStripSeparator());
        Op(MCarpeta, "Cambiar carpeta…", "Change folder…", OtraCarpeta); var normal = Op(MCarpeta, "Volver", "Back", () => Usar(Anterior)); Op(MCarpeta, "Ver la carpeta", "Open the folder", VerCarpeta);
        MCarpeta.Opening += (s, v) => { ruta.Text = T("Guarda en: ", "Saving to: ") + (Carpeta.Length > 60 ? "…" + Carpeta.Substring(Carpeta.Length - 58) : Carpeta).Replace("&", "&&"); normal.Visible = Anterior != ""; normal.Text = T("Volver a ", "Back to ") + Path.GetFileName(Anterior.TrimEnd('\\')).Replace("&", "&&"); normal.ToolTipText = Anterior; };
        Tomar.MouseUp += (s, v) => { if (v.Button == MouseButtons.Right) Desplegar(MCamara, Tomar); }; Abrir.MouseUp += (s, v) => { if (v.Button == MouseButtons.Right) Desplegar(MCarpeta, Abrir); };
        foreach (var m in new[] { MCamara, MCarpeta }) m.Closed += (s, v) => { if (v.CloseReason == ToolStripDropDownCloseReason.Keyboard) SetForegroundWindow(previa); };
        Icono = new NotifyIcon { Icon = Dibujo(), Text = "Capturas", ContextMenuStrip = menu, Visible = true }; Icono.MouseClick += (s, v) => { if (v.Button == MouseButtons.Left) Mostrar(); };
        Pintar(); Textos();
        MouseDown += (s, v) => agarre = v.Location; MouseMove += (s, v) => { if (v.Button == MouseButtons.Left) Location = new Point(Left + v.X - agarre.X, Top + v.Y - agarre.Y); };
        aviso.Tick += (s, v) => { aviso.Stop(); Ver("listo", Azul, 0); Textos(); };
        FormClosing += (s, v) => { Icono.Visible = false; PostThreadMessage(idOido, 0x12, IntPtr.Zero, IntPtr.Zero); for (int i = 0; i < 500 && Thread.VolatileRead(ref pendientes) > 0; i++) Thread.Sleep(20); };
    }
    void Ver(string estado, Color c, int ms) { Estado = estado; Tomar.BackColor = c; Tomar.Invalidate(); aviso.Stop(); if (ms > 0) { aviso.Interval = ms; aviso.Start(); } }
    // Camara y cuantas llevas; un visto al guardar y una exclamacion si no se pudo.
    void PintarTomar(object s, PaintEventArgs v) {
        string g = Estado == "guardada" ? "\uE73E" : Estado == "fallo" ? "\uE783" : "\uE722", n = Hechas == 0 ? "" : Hechas > 999 ? "999+" : Hechas.ToString(); var f = TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding;
        int a = TextRenderer.MeasureText(v.Graphics, g, simbolos, Size.Empty, f).Width, b = n == "" ? 0 : TextRenderer.MeasureText(v.Graphics, n, Font, Size.Empty, f).Width + 5, x = (Tomar.Width - a - b) / 2;
        TextRenderer.DrawText(v.Graphics, g, simbolos, new Rectangle(x, 0, a + 2, Tomar.Height), Color.White, f); if (n != "") TextRenderer.DrawText(v.Graphics, n, Font, new Rectangle(x + a + 5, 0, b + 4, Tomar.Height), Color.White, f);
    }
    Button Boton(string texto, ref int x, int y, int ancho, int alto, float e, Color c) {
        var b = new Button { Text = texto, Left = x, Top = y, Width = (int)(ancho * e), Height = alto, BackColor = c, ForeColor = Color.White, FlatStyle = FlatStyle.Flat, TabStop = false };
        b.FlatAppearance.BorderSize = 0; Controls.Add(b); x += b.Width + (int)(3 * e); return b;
    }
    // No roba el foco (los menus abiertos siguen abiertos al capturar) ni sale en la barra de tareas o en Alt+Tab: solo junto al reloj. Sin ShowInTaskbar: le pondria una ventana duena y, minimizada, no recibiria el aviso de mostrarse.
    protected override CreateParams CreateParams { get { var p = base.CreateParams; p.ExStyle = p.ExStyle & ~0x40000 | 0x08000000 | 0x80 | 0x8; return p; } }
    protected override bool ShowWithoutActivation { get { return true; } }
    // Windows deja esta ventana fuera de las capturas.
    protected override void OnHandleCreated(EventArgs e) { base.OnHandleCreated(e); mio = Handle; Oculta = SetWindowDisplayAffinity(Handle, 0x11); Keys k;
        try { if (File.Exists(Ajustes) && Enum.TryParse(File.ReadAllText(Ajustes).Trim(), out k) && Vale(k)) Atajo = k; } catch (IOException) { } Poner(Atajo); if (oido == null) { oir = Oir; oido = new Thread(Escuchar, 262144) { IsBackground = true, Priority = ThreadPriority.AboveNormal }; oido.Start(); } }
    protected override void WndProc(ref Message m) {
        if (m.Msg == 0x312 || m.Msg == 0x8001) Capturar(Screen.FromPoint(Cursor.Position), true); else if (m.Msg == Volver && Volver != 0) Mostrar(); base.WndProc(ref m);
        if (m.Msg == 0x24) Marshal.WriteInt64(m.LParam, 24, 0);      // sin el alto minimo que impone Windows
    }
    // La barra nunca toma el foco; el menu si lo necesita, para cerrarse al hacer clic fuera.
    public void Desplegar(ContextMenuStrip m, Control b) { previa = GetForegroundWindow(); SetForegroundWindow(Handle); m.Show(b, new Point(0, 0), ToolStripDropDownDirection.AboveRight); }
    void VerCarpeta() { try { Directory.CreateDirectory(Carpeta); System.Diagnostics.Process.Start(Carpeta); } catch (Exception ex) { Fallo(ex.Message); } }
    void OtraCarpeta() {
        using (var d = new FolderBrowserDialog { Description = T("¿Dónde guardo las capturas?", "Where should screenshots be saved?"), SelectedPath = Directory.Exists(Carpeta) ? Carpeta : "", ShowNewFolderButton = true })
        using (var arriba = new Form { TopMost = true }) { var h = arriba.Handle; if (d.ShowDialog(arriba) == DialogResult.OK) Usar(d.SelectedPath); }
    }
    public void Usar(string f) { if (string.Equals(f, Carpeta, StringComparison.OrdinalIgnoreCase)) return; Anterior = Carpeta; Carpeta = f; Textos(); try { File.WriteAllLines(DondeCarpeta, new[] { Carpeta, Anterior }); } catch (Exception ex) { Fallo(ex.Message); } }

    // La tecla del atajo se queda aqui entera, al pulsarla y al soltarla: si no, Brave recibe el soltar y corta el desplazamiento con la rueda.
    // Solo compara con tu atajo; las demas teclas pasan sin mirarse ni guardarse.
    // Escucha en su propio hilo: si la barra esta ocupada, Windows no se salta el aviso de soltar la tecla ni se pierde la captura siguiente.
    void Escuchar() { idOido = GetCurrentThreadId(); gancho = SetWindowsHookEx(13, oir, GetModuleHandle(null), 0); Message m; while (GetMessage(out m, IntPtr.Zero, 0, 0) > 0) { } UnhookWindowsHookEx(gancho); }
    IntPtr Oir(int n, IntPtr que, IntPtr dato) {
        if (n == 0 && !eligiendo && AtajoListo && Marshal.ReadInt32(dato) == (int)(Atajo & Keys.KeyCode)) {
            int q = (int)que; bool baja = q == 0x100 || q == 0x104;
            if (!baja) { if (comida) { comida = false; return (IntPtr)1; } }
            else if (comida) return (IntPtr)1;
            else if (Abajo(0x11) == ((Atajo & Keys.Control) != 0) && Abajo(0x12) == ((Atajo & Keys.Alt) != 0) && Abajo(0x10) == ((Atajo & Keys.Shift) != 0) && !Abajo(0x5B) && !Abajo(0x5C)) { comida = true; PostMessage(mio, 0x8001, IntPtr.Zero, IntPtr.Zero); return (IntPtr)1; }
        }
        return CallNextHookEx(gancho, n, que, dato);
    }
    static bool Abajo(int k) { return (GetAsyncKeyState(k) & 0x8000) != 0; }
    public void Esconder() { Hide(); if (!File.Exists(Ajustes)) { Guarda(); Icono.ShowBalloonTip(4000, "Capturas", T("Sigo aquí, junto al reloj. ", "Still here, next to the clock. ") + Nombre(Atajo) + T(" captura.", " captures."), ToolTipIcon.None); } }
    public void Mostrar() { if (Nota != null) Nota.Hide(); Show(); TopMost = false; TopMost = true; }
    static void Luego(Action a) { var t = new System.Windows.Forms.Timer { Interval = 300 }; t.Tick += (s, v) => { t.Dispose(); a(); }; t.Start(); }      // que se cierre el menu antes
    void Guarda() { try { File.WriteAllText(Ajustes, Atajo.ToString()); } catch (Exception ex) { Fallo(ex.Message); } }

    // Una letra o numero sin Ctrl, Alt o Win dejaria esa tecla inservible para escribir.
    public static bool Vale(Keys k) {
        var c = k & Keys.KeyCode; if (c == Keys.None || c == Keys.ControlKey || c == Keys.ShiftKey || c == Keys.Menu || c == Keys.LWin || c == Keys.RWin || c == Keys.Escape) return false;
        return (k & (Keys.Control | Keys.Alt)) != 0 || (c >= Keys.F1 && c <= Keys.F24) || c == Keys.PrintScreen || c == Keys.Pause || c == Keys.Scroll || c == Keys.Insert;
    }
    public static string Nombre(Keys k) {
        var c = k & Keys.KeyCode; string n = c == Keys.PrintScreen ? T("Impr Pant", "PrtScn") : c == Keys.Pause ? T("Pausa", "Pause") : c >= Keys.D0 && c <= Keys.D9 ? ((int)(c - Keys.D0)).ToString() : c == Keys.Space ? T("Espacio", "Space") : c.ToString();
        return ((k & Keys.Control) != 0 ? "Ctrl+" : "") + ((k & Keys.Alt) != 0 ? "Alt+" : "") + ((k & Keys.Shift) != 0 ? T("Mayús+", "Shift+") : "") + n;
    }
    public bool Poner(Keys k) {
        UnregisterHotKey(Handle, 1); uint mod = 0x4000u | ((k & Keys.Alt) != 0 ? 1u : 0) | ((k & Keys.Control) != 0 ? 2u : 0) | ((k & Keys.Shift) != 0 ? 4u : 0);
        AtajoListo = RegisterHotKey(Handle, 1, mod, (uint)(k & Keys.KeyCode)); if (AtajoListo) Atajo = k;
        TextoAtajo(); return AtajoListo;
    }
    public bool Cambiar(Keys k) { var viejo = Atajo; if (Vale(k) && Poner(k)) { Guarda(); return true; } Poner(viejo); return false; }
    void Elegir() {
        if (eligiendo) return; eligiendo = true; comida = false; UnregisterHotKey(Handle, 1); Keys elegido = Keys.None;
        using (var d = new Form { Text = T("Atajo para capturar", "Capture shortcut"), ShowInTaskbar = false, FormBorderStyle = FormBorderStyle.FixedDialog, MaximizeBox = false, MinimizeBox = false, TopMost = true, KeyPreview = true, StartPosition = FormStartPosition.CenterScreen, BackColor = Fondo, ForeColor = Tinta, Font = Font, ClientSize = new Size(Tomar.Height * 15, Tomar.Height * 5) }) {
            var l = new Label { Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleCenter, Text = T("Pulsa la combinación que quieras.\nPor ejemplo: F8, Impr Pant o Ctrl+Alt+S.\n\nEsc para dejarlo como está.", "Press the combination you want.\nFor example: F8, PrtScn or Ctrl+Alt+S.\n\nEsc to leave it as it is.") }; d.Controls.Add(l);
            KeyEventHandler f = (s, v) => { v.Handled = v.SuppressKeyPress = true; if (v.KeyCode == Keys.Escape) { d.Close(); return; } if (!Vale(v.KeyData)) { if (v.KeyCode != Keys.ControlKey && v.KeyCode != Keys.Menu && v.KeyCode != Keys.ShiftKey) l.Text = T("Esa tecla sola la necesitas para escribir.\nSúmale Ctrl o Alt, o usa una tecla F.", "You need that key for typing.\nAdd Ctrl or Alt, or use an F key."); return; }
                if (Cambiar(v.KeyData)) { elegido = v.KeyData; d.Close(); } else { UnregisterHotKey(Handle, 1); l.Text = Nombre(v.KeyData) + T(" ya lo usa otro programa.\nPrueba con otra combinación.", " is used by another program.\nTry another combination."); } };
            d.KeyDown += f; d.KeyUp += (s, v) => { if (v.KeyCode == Keys.PrintScreen) f(s, v); }; d.ShowDialog();
        }
        if (elegido == Keys.None) Poner(Atajo); eligiendo = false;
    }
    static Icon Dibujo() { try { return Icon.ExtractAssociatedIcon(typeof(Capturas).Assembly.Location); } catch (ArgumentException) { return SystemIcons.Application; } }
    protected override void OnPaint(PaintEventArgs e) { using (var l = new Pen(Filo, 2)) e.Graphics.DrawPath(l, borde); using (var b = new SolidBrush(Puntos)) for (int i = 0; i < 3; i++) e.Graphics.FillEllipse(b, 5, Height / 2 - 8 + i * 6, 3, 3); }

    // Minimizada, cada captura con el atajo muestra el aviso. Con la barra a la vista basta su visto verde.
    public Noti Nota;
    void Avisar(Screen s) {
        if (Visible) return; if (Nota == null) { Nota = new Noti(Tomar.Height / 26f); Nota.Click += (o, v) => { Nota.Hide(); VerCarpeta(); }; }
        Nota.Mostrar(T("Captura guardada", "Screenshot saved") + " · " + Hechas, T("Clic para ver la carpeta", "Click to open the folder"), s.WorkingArea);
    }
    void Capturar(Screen s, bool atajo = false) {
        DateTime cuando = DateTime.Now; var r = s.Bounds; string donde = Carpeta, nombre = T("Captura ", "Screenshot "); if (Thread.VolatileRead(ref pendientes) > 20) { Fallo(T("El disco va lento: espera un momento", "The disk is slow: wait a moment")); return; }
        Interlocked.Increment(ref pendientes);
        new Thread(() => {
            string error = null; Bitmap m = null;
            try {
                m = new Bitmap(r.Width, r.Height, PixelFormat.Format32bppRgb); using (var g = Graphics.FromImage(m)) g.CopyFromScreen(r.Location, Point.Empty, r.Size);
                Thread.CurrentThread.Priority = ThreadPriority.BelowNormal;      // guardar no le quita fluidez a lo demas
                lock (turno) {
                    Directory.CreateDirectory(donde); string b = Path.Combine(donde, nombre + cuando.ToString("yyyy-MM-dd HH-mm-ss-fff")), f = b + ".png"; for (int i = 2; File.Exists(f); i++) f = b + " (" + i + ").png";
                    m.Save(f, ImageFormat.Png); } }
            catch (Exception ex) { error = ex.Message; }
            finally { if (m != null) m.Dispose(); Interlocked.Decrement(ref pendientes); }
            try { BeginInvoke((Action)(() => { if (error != null) Fallo(error); else { Hechas++; Ver("guardada", Verde, 700); Contador(); if (atajo) Avisar(s); } })); } catch (InvalidOperationException) { }
        }).Start();
    }
    void Fallo(string que) { Icono.ShowBalloonTip(4000, T("No se guardó la captura", "Screenshot not saved"), que, ToolTipIcon.Warning); Ver("fallo", Rojo, 2500); ayuda.SetToolTip(Tomar, que); }

    // Medidas reales en cada monitor, aunque tengan escalas distintas.
    static void Escala() { try { if (SetProcessDpiAwarenessContext((IntPtr)(-4))) return; } catch (EntryPointNotFoundException) { } SetProcessDPIAware(); }

    [STAThread] public static void Main(string[] a) {
        Escala(); bool inicio = Array.IndexOf(a, "--inicio") >= 0, nueva; a = Array.FindAll(a, x => x != "--inicio"); if (a.Length > 0) { Carpeta = a[0]; Ajustes = Path.Combine(a[0], "atajo.txt"); }
        using (new Mutex(true, "Capturas de Sax" + (a.Length > 0 ? " prueba" : ""), out nueva)) { if (!nueva) { if (!inicio) PostMessage((IntPtr)0xFFFF, Volver, IntPtr.Zero, IntPtr.Zero); return; } Application.EnableVisualStyles(); var c = new Capturas();
            if (inicio) { c.FormClosed += (s, v) => Application.ExitThread(); c.CreateControl(); GC.KeepAlive(c.Handle); Application.Run(); } else Application.Run(c); }      // con Windows: directa junto al reloj
    }
}

// Aviso propio: sin sonido, no quita el foco y no sale en las capturas.
public class Noti : Form {
    [DllImport("user32.dll")] static extern bool SetWindowDisplayAffinity(IntPtr h, uint a);
    [DllImport("user32.dll")] static extern bool SetWindowPos(IntPtr h, IntPtr tras, int x, int y, int an, int al, uint f);
    readonly System.Windows.Forms.Timer reloj = new System.Windows.Forms.Timer { Interval = 1800 }; readonly float e; readonly Font chica = new Font("Segoe UI", 8.5f), visto = new Font("Segoe MDL2 Assets", 13f); string uno = "", dos = "";
    public Noti(float escala) {
        e = escala; AutoScaleMode = AutoScaleMode.None; FormBorderStyle = FormBorderStyle.None; StartPosition = FormStartPosition.Manual; DoubleBuffered = true; Cursor = Cursors.Hand; Font = new Font("Segoe UI Semibold", 9.5f);
        ClientSize = new Size((int)(218 * e), (int)(48 * e)); reloj.Tick += (s, v) => { reloj.Stop(); Hide(); };
    }
    protected override CreateParams CreateParams { get { var p = base.CreateParams; p.ExStyle = p.ExStyle & ~0x40000 | 0x08000000 | 0x80 | 0x8; return p; } }
    protected override bool ShowWithoutActivation { get { return true; } }
    protected override void OnHandleCreated(EventArgs v) { base.OnHandleCreated(v); SetWindowDisplayAffinity(Handle, 0x11); }
    public void Mostrar(string a, string b, Rectangle zona) {
        uno = a; dos = b; BackColor = Capturas.Fondo; int m = (int)(14 * e); Location = new Point(zona.Right - Width - m, zona.Bottom - Height - m); Invalidate(); Show(); SetWindowPos(Handle, (IntPtr)(-1), 0, 0, 0, 0, 0x13); reloj.Stop(); reloj.Start();
    }
    protected override void OnPaint(PaintEventArgs v) {
        var g = v.Graphics; var f = TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding | TextFormatFlags.EndEllipsis; int x = (int)(44 * e), h = Height / 2;
        using (var b = new SolidBrush(Capturas.Verde)) g.FillRectangle(b, 0, 0, (int)(4 * e), Height); using (var l = new Pen(Capturas.Puntos)) g.DrawRectangle(l, 0, 0, Width - 1, Height - 1);
        TextRenderer.DrawText(g, "\uE73E", visto, new Rectangle((int)(14 * e), 0, x, Height), Capturas.Dia ? Capturas.Verde : Color.FromArgb(94, 200, 150), f);
        TextRenderer.DrawText(g, uno, Font, new Rectangle(x, (int)(5 * e), Width - x - 6, h - (int)(4 * e)), Capturas.Tinta, f); TextRenderer.DrawText(g, dos, chica, new Rectangle(x, h, Width - x - 6, h - (int)(5 * e)), Capturas.Suave, f);
    }
}

// Los menus siguen el modo noche o dia.
class Menus : ToolStripProfessionalRenderer {
    public Menus() : base(new Tonos()) { RoundedEdges = false; }
    protected override void OnRenderItemText(ToolStripItemTextRenderEventArgs e) { if (e.Item.Enabled) base.OnRenderItemText(e); else TextRenderer.DrawText(e.Graphics, e.Text, e.TextFont, e.TextRectangle, Capturas.Suave, e.TextFormat); }
}
class Tonos : ProfessionalColorTable {
    public override Color ToolStripDropDownBackground { get { return Capturas.Fondo; } }
    public override Color MenuBorder { get { return Capturas.Puntos; } }
    public override Color MenuItemSelected { get { return Capturas.Gris; } }
    public override Color MenuItemBorder { get { return Capturas.Gris; } }
    public override Color SeparatorDark { get { return Capturas.Puntos; } }
}
