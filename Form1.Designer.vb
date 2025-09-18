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
        txtfirstname = New TextBox()
        txtlastname = New TextBox()
        Label1 = New Label()
        Label2 = New Label()
        DataGrid = New DataGridView()
        btnremove = New Button()
        btnedit = New Button()
        btnadd = New Button()
        CType(DataGrid, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' txtfirstname
        ' 
        txtfirstname.Location = New Point(208, 66)
        txtfirstname.Name = "txtfirstname"
        txtfirstname.Size = New Size(154, 23)
        txtfirstname.TabIndex = 0
        ' 
        ' txtlastname
        ' 
        txtlastname.Location = New Point(208, 116)
        txtlastname.Name = "txtlastname"
        txtlastname.Size = New Size(154, 23)
        txtlastname.TabIndex = 1
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Location = New Point(105, 69)
        Label1.Name = "Label1"
        Label1.Size = New Size(64, 15)
        Label1.TabIndex = 2
        Label1.Text = "First Name"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Location = New Point(105, 119)
        Label2.Name = "Label2"
        Label2.Size = New Size(63, 15)
        Label2.TabIndex = 3
        Label2.Text = "Last Name"
        ' 
        ' DataGrid
        ' 
        DataGrid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        DataGrid.Location = New Point(423, 12)
        DataGrid.Name = "DataGrid"
        DataGrid.Size = New Size(342, 290)
        DataGrid.TabIndex = 4
        ' 
        ' btnremove
        ' 
        btnremove.Location = New Point(423, 324)
        btnremove.Name = "btnremove"
        btnremove.Size = New Size(94, 23)
        btnremove.TabIndex = 5
        btnremove.Text = "Remove"
        btnremove.UseVisualStyleBackColor = True
        ' 
        ' btnedit
        ' 
        btnedit.Location = New Point(671, 324)
        btnedit.Name = "btnedit"
        btnedit.Size = New Size(94, 23)
        btnedit.TabIndex = 6
        btnedit.Text = "Edit Student"
        btnedit.UseVisualStyleBackColor = True
        ' 
        ' btnadd
        ' 
        btnadd.Location = New Point(281, 169)
        btnadd.Name = "btnadd"
        btnadd.Size = New Size(81, 25)
        btnadd.TabIndex = 7
        btnadd.Text = "Add Student"
        btnadd.UseVisualStyleBackColor = True
        ' 
        ' Form1
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(800, 450)
        Controls.Add(btnadd)
        Controls.Add(btnedit)
        Controls.Add(btnremove)
        Controls.Add(DataGrid)
        Controls.Add(Label2)
        Controls.Add(Label1)
        Controls.Add(txtlastname)
        Controls.Add(txtfirstname)
        Name = "Form1"
        Text = "Form1"
        CType(DataGrid, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents txtfirstname As TextBox
    Friend WithEvents txtlastname As TextBox
    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents DataGrid As DataGridView
    Friend WithEvents btnremove As Button
    Friend WithEvents btnedit As Button
    Friend WithEvents btnadd As Button

End Class
