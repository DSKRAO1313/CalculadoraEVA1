<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Form1
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        components = New ComponentModel.Container()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Form1))
        txtDisplay = New TextBox()
        ImageList1 = New ImageList(components)
        btn7 = New Button()
        btn8 = New Button()
        btn9 = New Button()
        btnMulti = New Button()
        btn4 = New Button()
        btn5 = New Button()
        btn6 = New Button()
        btnResta = New Button()
        btn1 = New Button()
        btn2 = New Button()
        btn3 = New Button()
        btnSuma = New Button()
        btn0 = New Button()
        btnigual = New Button()
        btnBorrar = New Button()
        btnDiv = New Button()
        PictureBox1 = New PictureBox()
        CType(PictureBox1, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' txtDisplay
        ' 
        txtDisplay.Location = New Point(12, 116)
        txtDisplay.Multiline = True
        txtDisplay.Name = "txtDisplay"
        txtDisplay.Size = New Size(277, 29)
        txtDisplay.TabIndex = 0
        ' 
        ' ImageList1
        ' 
        ImageList1.ColorDepth = ColorDepth.Depth32Bit
        ImageList1.ImageSize = New Size(16, 16)
        ImageList1.TransparentColor = Color.Transparent
        ' 
        ' btn7
        ' 
        btn7.Location = New Point(12, 226)
        btn7.Name = "btn7"
        btn7.Size = New Size(56, 54)
        btn7.TabIndex = 1
        btn7.Text = "7"
        btn7.UseVisualStyleBackColor = True
        ' 
        ' btn8
        ' 
        btn8.Location = New Point(74, 226)
        btn8.Name = "btn8"
        btn8.Size = New Size(56, 54)
        btn8.TabIndex = 2
        btn8.Text = "8"
        btn8.UseVisualStyleBackColor = True
        ' 
        ' btn9
        ' 
        btn9.Location = New Point(136, 226)
        btn9.Name = "btn9"
        btn9.Size = New Size(56, 54)
        btn9.TabIndex = 3
        btn9.Text = "9"
        btn9.UseVisualStyleBackColor = True
        ' 
        ' btnMulti
        ' 
        btnMulti.Location = New Point(198, 226)
        btnMulti.Name = "btnMulti"
        btnMulti.Size = New Size(56, 54)
        btnMulti.TabIndex = 4
        btnMulti.Text = "*"
        btnMulti.UseVisualStyleBackColor = True
        ' 
        ' btn4
        ' 
        btn4.Location = New Point(12, 286)
        btn4.Name = "btn4"
        btn4.Size = New Size(56, 54)
        btn4.TabIndex = 5
        btn4.Text = "4"
        btn4.UseVisualStyleBackColor = True
        ' 
        ' btn5
        ' 
        btn5.Location = New Point(74, 286)
        btn5.Name = "btn5"
        btn5.Size = New Size(56, 54)
        btn5.TabIndex = 6
        btn5.Text = "5"
        btn5.UseVisualStyleBackColor = True
        ' 
        ' btn6
        ' 
        btn6.Location = New Point(136, 286)
        btn6.Name = "btn6"
        btn6.Size = New Size(56, 54)
        btn6.TabIndex = 6
        btn6.Text = "6"
        btn6.UseVisualStyleBackColor = True
        ' 
        ' btnResta
        ' 
        btnResta.Location = New Point(198, 286)
        btnResta.Name = "btnResta"
        btnResta.Size = New Size(56, 54)
        btnResta.TabIndex = 8
        btnResta.Text = "-"
        btnResta.UseVisualStyleBackColor = True
        ' 
        ' btn1
        ' 
        btn1.Location = New Point(12, 346)
        btn1.Name = "btn1"
        btn1.Size = New Size(56, 54)
        btn1.TabIndex = 9
        btn1.Text = "1"
        btn1.UseVisualStyleBackColor = True
        ' 
        ' btn2
        ' 
        btn2.Location = New Point(74, 346)
        btn2.Name = "btn2"
        btn2.Size = New Size(56, 54)
        btn2.TabIndex = 10
        btn2.Text = "2"
        btn2.UseVisualStyleBackColor = True
        ' 
        ' btn3
        ' 
        btn3.Location = New Point(136, 346)
        btn3.Name = "btn3"
        btn3.Size = New Size(56, 54)
        btn3.TabIndex = 11
        btn3.Text = "3"
        btn3.UseVisualStyleBackColor = True
        ' 
        ' btnSuma
        ' 
        btnSuma.Location = New Point(198, 346)
        btnSuma.Name = "btnSuma"
        btnSuma.Size = New Size(56, 54)
        btnSuma.TabIndex = 12
        btnSuma.Text = "+"
        btnSuma.UseVisualStyleBackColor = True
        ' 
        ' btn0
        ' 
        btn0.Location = New Point(12, 435)
        btn0.Name = "btn0"
        btn0.Size = New Size(118, 54)
        btn0.TabIndex = 13
        btn0.Text = "0"
        btn0.UseVisualStyleBackColor = True
        ' 
        ' btnigual
        ' 
        btnigual.Location = New Point(136, 435)
        btnigual.Name = "btnigual"
        btnigual.Size = New Size(118, 54)
        btnigual.TabIndex = 14
        btnigual.Text = "="
        btnigual.UseVisualStyleBackColor = True
        ' 
        ' btnBorrar
        ' 
        btnBorrar.Location = New Point(12, 166)
        btnBorrar.Name = "btnBorrar"
        btnBorrar.Size = New Size(180, 54)
        btnBorrar.TabIndex = 15
        btnBorrar.Text = "Borrar"
        btnBorrar.UseVisualStyleBackColor = True
        ' 
        ' btnDiv
        ' 
        btnDiv.Location = New Point(198, 166)
        btnDiv.Name = "btnDiv"
        btnDiv.Size = New Size(56, 54)
        btnDiv.TabIndex = 16
        btnDiv.Text = "/"
        btnDiv.UseVisualStyleBackColor = True
        ' 
        ' PictureBox1
        ' 
        PictureBox1.Image = CType(resources.GetObject("PictureBox1.Image"), Image)
        PictureBox1.Location = New Point(35, 24)
        PictureBox1.Name = "PictureBox1"
        PictureBox1.Size = New Size(236, 61)
        PictureBox1.SizeMode = PictureBoxSizeMode.Zoom
        PictureBox1.TabIndex = 17
        PictureBox1.TabStop = False
        ' 
        ' Form1
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = SystemColors.ActiveCaption
        ClientSize = New Size(320, 566)
        Controls.Add(PictureBox1)
        Controls.Add(btnDiv)
        Controls.Add(btnBorrar)
        Controls.Add(btnigual)
        Controls.Add(btn0)
        Controls.Add(btnSuma)
        Controls.Add(btn3)
        Controls.Add(btn2)
        Controls.Add(btn1)
        Controls.Add(btnResta)
        Controls.Add(btn6)
        Controls.Add(btn5)
        Controls.Add(btn4)
        Controls.Add(btnMulti)
        Controls.Add(btn9)
        Controls.Add(btn8)
        Controls.Add(btn7)
        Controls.Add(txtDisplay)
        Name = "Form1"
        Text = "Form1"
        TransparencyKey = Color.White
        CType(PictureBox1, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents txtDisplay As TextBox
    Friend WithEvents ImageList1 As ImageList
    Friend WithEvents btn7 As Button
    Friend WithEvents btn8 As Button
    Friend WithEvents btn9 As Button
    Friend WithEvents btnMulti As Button
    Friend WithEvents btn4 As Button
    Friend WithEvents btn5 As Button
    Friend WithEvents btn6 As Button
    Friend WithEvents btnResta As Button
    Friend WithEvents btn1 As Button
    Friend WithEvents btn2 As Button
    Friend WithEvents btn3 As Button
    Friend WithEvents btnSuma As Button
    Friend WithEvents btn0 As Button
    Friend WithEvents btnigual As Button
    Friend WithEvents btnBorrar As Button
    Friend WithEvents btnDiv As Button
    Friend WithEvents PictureBox1 As PictureBox

End Class
