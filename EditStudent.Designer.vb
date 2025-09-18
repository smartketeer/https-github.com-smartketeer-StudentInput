<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class EditStudent
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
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
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        txtupdatefirst = New TextBox()
        txtupdatelast = New TextBox()
        Label1 = New Label()
        Label2 = New Label()
        btncancel = New Button()
        btnupdate = New Button()
        SuspendLayout()
        ' 
        ' txtupdatefirst
        ' 
        txtupdatefirst.Location = New Point(182, 59)
        txtupdatefirst.Name = "txtupdatefirst"
        txtupdatefirst.Size = New Size(167, 23)
        txtupdatefirst.TabIndex = 0
        ' 
        ' txtupdatelast
        ' 
        txtupdatelast.Location = New Point(182, 105)
        txtupdatelast.Name = "txtupdatelast"
        txtupdatelast.Size = New Size(167, 23)
        txtupdatelast.TabIndex = 1
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Location = New Point(100, 62)
        Label1.Name = "Label1"
        Label1.Size = New Size(64, 15)
        Label1.TabIndex = 2
        Label1.Text = "First Name"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Location = New Point(100, 108)
        Label2.Name = "Label2"
        Label2.Size = New Size(63, 15)
        Label2.TabIndex = 3
        Label2.Text = "Last Name"
        ' 
        ' btncancel
        ' 
        btncancel.Location = New Point(182, 152)
        btncancel.Name = "btncancel"
        btncancel.Size = New Size(74, 25)
        btncancel.TabIndex = 4
        btncancel.Text = "Cancel"
        btncancel.UseVisualStyleBackColor = True
        ' 
        ' btnupdate
        ' 
        btnupdate.Location = New Point(275, 152)
        btnupdate.Name = "btnupdate"
        btnupdate.Size = New Size(74, 25)
        btnupdate.TabIndex = 5
        btnupdate.Text = "Update"
        btnupdate.UseVisualStyleBackColor = True
        ' 
        ' EditStudent
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(800, 450)
        Controls.Add(btnupdate)
        Controls.Add(btncancel)
        Controls.Add(Label2)
        Controls.Add(Label1)
        Controls.Add(txtupdatelast)
        Controls.Add(txtupdatefirst)
        Name = "EditStudent"
        Text = "EditStudent"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents txtupdatefirst As TextBox
    Friend WithEvents txtupdatelast As TextBox
    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents btncancel As Button
    Friend WithEvents btnupdate As Button
End Class
