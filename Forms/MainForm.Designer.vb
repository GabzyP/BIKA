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
        btnKeluar = New Button()
        host = New Panel()
        host.SuspendLayout()
        SuspendLayout()
        ' 
        ' btnKeluar
        ' 
        btnKeluar.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        btnKeluar.BackColor = Color.FromArgb(CByte(62), CByte(32), CByte(32))
        btnKeluar.Cursor = Cursors.Hand
        btnKeluar.FlatAppearance.BorderColor = Color.FromArgb(CByte(239), CByte(83), CByte(80))
        btnKeluar.FlatStyle = FlatStyle.Flat
        btnKeluar.Font = New Font("Segoe UI", 9.5F, FontStyle.Bold)
        btnKeluar.ForeColor = Color.FromArgb(CByte(255), CByte(205), CByte(210))
        btnKeluar.Location = New Point(1740, 18)
        btnKeluar.Margin = New Padding(4)
        btnKeluar.Name = "btnKeluar"
        btnKeluar.Size = New Size(147, 51)
        btnKeluar.TabIndex = 0
        btnKeluar.Text = "KELUAR"
        btnKeluar.UseVisualStyleBackColor = False
        ' 
        ' host
        ' 
        host.BackColor = Color.FromArgb(CByte(13), CByte(18), CByte(22))
        host.Controls.Add(btnKeluar)
        host.Dock = DockStyle.Fill
        host.Location = New Point(4, 96)
        host.Margin = New Padding(4)
        host.Name = "host"
        host.Size = New Size(1912, 1100)
        host.TabIndex = 1
        ' 
        ' MainForm
        ' 
        AutoScaleDimensions = New SizeF(144.0F, 144.0F)
        AutoScaleMode = AutoScaleMode.Dpi
        BackColor = Color.FromArgb(CByte(13), CByte(18), CByte(22))
        ClientSize = New Size(1920, 1200)
        Controls.Add(host)
        Margin = New Padding(4)
        MinimumSize = New Size(1650, 1050)
        Name = "MainForm"
        Padding = New Padding(4, 96, 4, 4)
        Text = "SI-BIKA"
        WindowState = FormWindowState.Maximized
        host.ResumeLayout(False)
        ResumeLayout(False)
    End Sub

    Friend WithEvents btnKeluar As System.Windows.Forms.Button
    Friend WithEvents host As System.Windows.Forms.Panel
End Class
