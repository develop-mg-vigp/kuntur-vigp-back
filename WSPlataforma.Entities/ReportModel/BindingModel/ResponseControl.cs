using System;

namespace WSPlataforma.Entities.ReportModel.BindingModel
{
    public class ResponseControl
    {
        public ResponseControl(Response rpt)
        {
            this.response = rpt;
        }
        public Response response { get; set; }
        public Object Data { get; set; }
        public Object Message { get; set; }
        public Object Data2 { get; set; }
    }

    public enum Response
    {
        Ok = 0,
        Fail = 1
    }


}
