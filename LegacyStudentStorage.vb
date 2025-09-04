
Imports LAERN_USE.DomainModels
Namespace ExternalSources 'مصدر خارجي	مصدر تخزين قديم غير متوافق

    '🧱 1. ExternalSources: الكلاس الأصلي غير المتوافق
    'الكود أو المكتبات الخارجية غير المعدّلة
    Public Class LegacyStudentStorage ' ← مصدر خارجي غير معدل (كود قديم بصيغة مختلفة)


        '''  هنا طبق الخطوة الثانية للنمط🔌 2. Adapter Pattern ⇄ OCP + LSP 
        ''' ''' 🔎 ماذا يحدث؟
        ''' 
        '''مصدر قديم يعيد كائن بدون دعم للعمليات الحديثة مثل Create أو Delete
        '''لكن يمكن استخدامه لأن المحول يوفر التوافق اللازم

        Public Function Load(id As Integer) As STUDENT4
            ' مثال على تحميل البيانات من مصدر قديم
            Return New STUDENT4 With {.Id = id, .Name = "طالب من مصدر خارجي", .Age = 18}
        End Function
    End Class
End Namespace