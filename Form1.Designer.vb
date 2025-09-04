<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Form1
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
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

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        btnAdd = New Button()
        BtnLoadData = New Button()
        txtNAME = New TextBox()
        TextBox2 = New TextBox()
        txtAGE = New TextBox()
        txtId = New TextBox()
        DataGridView1 = New DataGridView()
        ComboStorage = New ComboBox()
        CType(DataGridView1, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' btnAdd
        ' 
        btnAdd.Location = New Point(356, 233)
        btnAdd.Name = "btnAdd"
        btnAdd.Size = New Size(75, 33)
        btnAdd.TabIndex = 0
        btnAdd.Text = "ADD_STUDENT"
        btnAdd.UseVisualStyleBackColor = True
        ' 
        ' BtnLoadData
        ' 
        BtnLoadData.Location = New Point(465, 238)
        BtnLoadData.Name = "BtnLoadData"
        BtnLoadData.Size = New Size(75, 23)
        BtnLoadData.TabIndex = 1
        BtnLoadData.Text = "oadData"
        BtnLoadData.UseVisualStyleBackColor = True
        ' 
        ' txtNAME
        ' 
        txtNAME.Location = New Point(651, 60)
        txtNAME.Multiline = True
        txtNAME.Name = "txtNAME"
        txtNAME.Size = New Size(100, 23)
        txtNAME.TabIndex = 2
        ' 
        ' TextBox2
        ' 
        TextBox2.Location = New Point(651, 144)
        TextBox2.Name = "TextBox2"
        TextBox2.Size = New Size(100, 23)
        TextBox2.TabIndex = 3
        ' 
        ' txtAGE
        ' 
        txtAGE.Location = New Point(651, 99)
        txtAGE.Name = "txtAGE"
        txtAGE.Size = New Size(100, 23)
        txtAGE.TabIndex = 4
        ' 
        ' txtId
        ' 
        txtId.Location = New Point(651, 21)
        txtId.Name = "txtId"
        txtId.Size = New Size(100, 23)
        txtId.TabIndex = 5
        ' 
        ' DataGridView1
        ' 
        DataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        DataGridView1.Location = New Point(62, 8)
        DataGridView1.Name = "DataGridView1"
        DataGridView1.Size = New Size(520, 209)
        DataGridView1.TabIndex = 6
        ' 
        ' ComboStorage
        ' 
        ComboStorage.FormattingEnabled = True
        ComboStorage.Location = New Point(496, 283)
        ComboStorage.Name = "ComboStorage"
        ComboStorage.Size = New Size(121, 23)
        ComboStorage.TabIndex = 7
        ' 
        ' Form1
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(800, 450)
        Controls.Add(ComboStorage)
        Controls.Add(DataGridView1)
        Controls.Add(BtnLoadData)
        Controls.Add(btnAdd)
        Controls.Add(txtId)
        Controls.Add(txtAGE)
        Controls.Add(TextBox2)
        Controls.Add(txtNAME)
        Name = "Form1"
        Text = "Form1"
        CType(DataGridView1, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents btnAdd As Button
    Friend WithEvents BtnLoadData As Button
    Friend WithEvents txtNAME As TextBox
    Friend WithEvents TextBox2 As TextBox
    Friend WithEvents txtAGE As TextBox
    Friend WithEvents txtId As TextBox
    Friend WithEvents DataGridView1 As DataGridView
    Friend WithEvents ComboStorage As ComboBox

End Class
