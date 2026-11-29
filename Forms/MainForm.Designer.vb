<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class MainForm
    Inherits MaterialSkin.Controls.MaterialForm

    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    Private components As System.ComponentModel.IContainer

    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        btnKeluar = New System.Windows.Forms.Button()
        host = New System.Windows.Forms.Panel()
        SuspendLayout()
        '
        'btnKeluar
        '
        btnKeluar.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        btnKeluar.BackColor = System.Drawing.Color.FromArgb(CByte(62), CByte(32), CByte(32))
        btnKeluar.Cursor = System.Windows.Forms.Cursors.Hand
        btnKeluar.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(CByte(239), CByte(83), CByte(80))
        btnKeluar.FlatAppearance.BorderSize = 1
        btnKeluar.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        btnKeluar.Font = New System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold)
        btnKeluar.ForeColor = System.Drawing.Color.FromArgb(CByte(255), CByte(205), CByte(210))
        btnKeluar.Location = New System.Drawing.Point(1160, 122)
        btnKeluar.Name = "btnKeluar"
        btnKeluar.Size = New System.Drawing.Size(98, 34)
        btnKeluar.TabIndex = 0
        btnKeluar.Text = "KELUAR"
        btnKeluar.UseVisualStyleBackColor = False
        '
        'host
        '
        host.BackColor = System.Drawing.Color.FromArgb(CByte(13), CByte(18), CByte(22))
        host.Dock = System.Windows.Forms.DockStyle.Fill
        host.Location = New System.Drawing.Point(3, 64)
        host.Name = "host"
        host.Size = New System.Drawing.Size(1274, 733)
        host.TabIndex = 1
        '
        'MainForm
        '
        AutoScaleDimensions = New System.Drawing.SizeF(96.0F, 96.0F)
        AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi
        BackColor = System.Drawing.Color.FromArgb(CByte(13), CByte(18), CByte(22))
        ClientSize = New System.Drawing.Size(1280, 800)
        Controls.Add(btnKeluar)
        Controls.Add(host)
        MinimumSize = New System.Drawing.Size(1100, 700)
        Name = "MainForm"
        Padding = New System.Windows.Forms.Padding(3, 64, 3, 3)
        Text = "SI-BIKA"
        WindowState = System.Windows.Forms.FormWindowState.Maximized
        ResumeLayout(False)
    End Sub

    Friend WithEvents btnKeluar As System.Windows.Forms.Button
    Friend WithEvents host As System.Windows.Forms.Panel
End Class
