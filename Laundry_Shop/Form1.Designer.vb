Imports System.Reflection.Emit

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
        DataGridView1 = New DataGridView()
        TextBox1 = New TextBox()
        TextBox2 = New TextBox()
        TextBox3 = New TextBox()
        TextBox4 = New TextBox()
        LabelCustomerID = New Label()
        LabelNickname = New Label()
        LabelPhoneNo = New Label()
        LabelAddress = New Label()
        ButtonNew = New Button()
        ButtonUpdate = New Button()
        ButtonDelete = New Button()
        ButtonSearch = New Button()
        ButtonClear = New Button()
        CType(DataGridView1, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' DataGridView1
        ' 
        DataGridView1.AllowUserToAddRows = False
        DataGridView1.BackgroundColor = SystemColors.ButtonFace
        DataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        DataGridView1.Location = New Point(707, 103)
        DataGridView1.Name = "DataGridView1"
        DataGridView1.ReadOnly = True
        DataGridView1.RowHeadersWidth = 51
        DataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        DataGridView1.Size = New Size(503, 370)
        DataGridView1.TabIndex = 0
        ' 
        ' TextBox1
        ' 
        TextBox1.Font = New Font("Segoe UI", 12.0F)
        TextBox1.Location = New Point(215, 188)
        TextBox1.Name = "TextBox1"
        TextBox1.Size = New Size(301, 34)
        TextBox1.TabIndex = 1
        ' 
        ' TextBox2
        ' 
        TextBox2.Font = New Font("Segoe UI", 12.0F)
        TextBox2.Location = New Point(215, 240)
        TextBox2.Name = "TextBox2"
        TextBox2.Size = New Size(301, 34)
        TextBox2.TabIndex = 2
        ' 
        ' TextBox3
        ' 
        TextBox3.Font = New Font("Segoe UI", 12.0F)
        TextBox3.Location = New Point(215, 296)
        TextBox3.Name = "TextBox3"
        TextBox3.Size = New Size(301, 34)
        TextBox3.TabIndex = 3
        ' 
        ' TextBox4
        ' 
        TextBox4.Font = New Font("Segoe UI", 12.0F)
        TextBox4.Location = New Point(215, 352)
        TextBox4.Name = "TextBox4"
        TextBox4.Size = New Size(301, 34)
        TextBox4.TabIndex = 4
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Segoe UI", 12.0F)
        Label1.Location = New Point(85, 195)
        Label1.Name = "Label1"
        Label1.Size = New Size(124, 28)
        Label1.TabIndex = 5
        Label1.Text = "Customer ID:"
        Label1.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Font = New Font("Segoe UI", 12.0F)
        Label2.Location = New Point(106, 246)
        Label2.Name = "Label2"
        Label2.Size = New Size(103, 28)
        Label2.TabIndex = 6
        Label2.Text = "Nickname:"
        Label2.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' Label3
        ' 
        LabelPhoneNo.AutoSize = True
        LabelPhoneNo.Font = New Font("Segoe UI", 12.0F)
        LabelPhoneNo.Location = New Point(61, 302)
        LabelPhoneNo.Name = "Label3"
        LabelPhoneNo.Size = New Size(148, 28)
        LabelPhoneNo.TabIndex = 7
        LabelPhoneNo.Text = "Phone Number:"
        LabelPhoneNo.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' Label4
        ' 
        LabelAddress.AutoSize = True
        LabelAddress.Font = New Font("Segoe UI", 12.0F)
        LabelAddress.Location = New Point(123, 358)
        LabelAddress.Name = "Label4"
        LabelAddress.Size = New Size(86, 28)
        LabelAddress.TabIndex = 8
        LabelAddress.Text = "Address:"
        LabelAddress.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' ButtonNew
        ' 
        ButtonNew.Font = New Font("Segoe UI", 12.0F)
        ButtonNew.Location = New Point(187, 424)
        ButtonNew.Name = "ButtonNew"
        ButtonNew.Size = New Size(94, 37)
        ButtonNew.TabIndex = 9
        ButtonNew.Text = "New"
        ButtonNew.UseVisualStyleBackColor = True
        ' 
        ' ButtonUpdate
        ' 
        ButtonUpdate.Font = New Font("Segoe UI", 12.0F)
        ButtonUpdate.Location = New Point(327, 424)
        ButtonUpdate.Name = "ButtonUpdate"
        ButtonUpdate.Size = New Size(94, 37)
        ButtonUpdate.TabIndex = 10
        ButtonUpdate.Text = "Update"
        ButtonUpdate.UseVisualStyleBackColor = True
        ' 
        ' ButtonDelete
        ' 
        ButtonDelete.Font = New Font("Segoe UI", 12.0F)
        ButtonDelete.Location = New Point(465, 424)
        ButtonDelete.Name = "ButtonDelete"
        ButtonDelete.Size = New Size(94, 37)
        ButtonDelete.TabIndex = 11
        ButtonDelete.Text = "Delete"
        ButtonDelete.UseVisualStyleBackColor = True
        ' 
        ' ButtonSearch
        ' 
        ButtonSearch.Font = New Font("Segoe UI", 12.0F)
        ButtonSearch.Location = New Point(522, 187)
        ButtonSearch.Name = "ButtonSearch"
        ButtonSearch.Size = New Size(94, 36)
        ButtonSearch.TabIndex = 12
        ButtonSearch.Text = "Search"
        ButtonSearch.UseVisualStyleBackColor = True
        ' 
        ' ButtonClear
        ' 
        ButtonClear.Font = New Font("Segoe UI", 12.0F)
        ButtonClear.Location = New Point(522, 243)
        ButtonClear.Name = "ButtonClear"
        ButtonClear.Size = New Size(94, 35)
        ButtonClear.TabIndex = 13
        ButtonClear.Text = "Clear"
        ButtonClear.UseVisualStyleBackColor = True
        ' 
        ' Form1
        ' 
        AutoScaleDimensions = New SizeF(8.0F, 20.0F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.LightBlue
        ClientSize = New Size(1259, 651)
        Controls.Add(ButtonClear)
        Controls.Add(ButtonSearch)
        Controls.Add(ButtonDelete)
        Controls.Add(ButtonUpdate)
        Controls.Add(ButtonNew)
        Controls.Add(LabelAddress)
        Controls.Add(LabelPhoneNo)
        Controls.Add(LabelNickname)
        Controls.Add(LabelCustomerID)
        Controls.Add(TextBox4)
        Controls.Add(TextBox3)
        Controls.Add(TextBox2)
        Controls.Add(TextBox1)
        Controls.Add(DataGridView1)
        Name = "Form1"
        Text = "Form1"
        CType(DataGridView1, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents DataGridView1 As DataGridView
    Friend WithEvents TextBox1 As TextBox
    Friend WithEvents TextBox2 As TextBox
    Friend WithEvents TextBox3 As TextBox
    Friend WithEvents TextBox4 As TextBox
    Friend WithEvents LabelCustomerID As Label
    Friend WithEvents LabelNickname As Label
    Friend WithEvents LabelPhoneNo As Label
    Friend WithEvents LabelAddress As Label
    Friend WithEvents ButtonNew As Button
    Friend WithEvents ButtonUpdate As Button
    Friend WithEvents ButtonDelete As Button
    Friend WithEvents ButtonSearch As Button
    Friend WithEvents ButtonClear As Button

End Class
