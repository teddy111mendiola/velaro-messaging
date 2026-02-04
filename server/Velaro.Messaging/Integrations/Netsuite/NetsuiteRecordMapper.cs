namespace Velaro.Messaging.Integrations.Netsuite
{
    public static class NetsuiteRecordMapper
    {
        // public static NetsuiteRecord MapToRecord(NetsuiteRecordViewModel viewModel, NetsuiteRecord record)
        // {
        //     if (record == null)
        //     {
        //         record = new NetsuiteRecord();
        //     }
        //
        //     record.Id = viewModel.Id;
        //     record.NickName = viewModel.NickName;
        //     record.RecordType = viewModel.RecordType;
        //     record.NetsuiteConfigurationId = viewModel.NetsuiteConfigurationId;
        //     record.Fields = viewModel.Fields.Select(x => new NetsuiteField
        //     {
        //         Editable = x.Editable,
        //         Id = x.Id,
        //         FieldName = x.FieldName,
        //         ParentFieldName = x.ParentFieldName,
        //         NetsuiteRecordId = x.NetsuiteRecordId,
        //         DefaultValue = new DefaultValue
        //         {
        //             Constant = x.DefaultValue.Constant,
        //             NetsuiteFieldId = x.Id,
        //             Links = x.DefaultValue.Links.Select(link => new DefaultLink
        //             {
        //                 Key = link.Key,
        //                 ObjectReference = link.ObjectReference
        //             }).ToList(),
        //         }
        //     }).ToList();
        //     return record;
        // }

        // public static NetsuiteRecordViewModel MapToViewModel(NetsuiteRecord record)
        // {
        //     if (record == null)
        //     {
        //         return null;
        //     }
        //     return new NetsuiteRecordViewModel
        //     {
        //         Id = record.Id,
        //         NickName = record.NickName,
        //         RecordType = record.RecordType,
        //         NetsuiteConfigurationId = record.NetsuiteConfigurationId,
        //         Fields = record.Fields.Select(x => new NetsuiteFieldViewModel
        //         {
        //             Editable = x.Editable,
        //             Id = x.Id,
        //             FieldName = x.FieldName,
        //             ParentFieldName = x.ParentFieldName,
        //             NetsuiteRecordId = x.NetsuiteRecordId,
        //             DefaultValue = new DefaultValueViewModel
        //             {
        //                 Constant = x.DefaultValue.Constant,
        //                 NetsuiteFieldId = x.DefaultValue.NetsuiteFieldId,
        //                 Links = x.DefaultValue.Links.Select(link => new DefaultLinkViewModel
        //                 {
        //                     Key = link.Key,
        //                     ObjectReference = link.ObjectReference
        //                 }).ToList()
        //             },
        //         }).ToList()
        //     };
        // }
    }
    
}