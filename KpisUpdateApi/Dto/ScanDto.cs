namespace KpisUpdateApi.Dto
{
    public class ScanDto
    {
        public int ProgramId { get; set; }

        public DateTime Fecha { get; set; }
        public TimeSpan Hora { get; set; }
        public int LineId { get; set; }
        public string scannerValue { get; set; }
        public string PartNumber { get; set; }
        public string ProgramDescription { get; set; }
    }
}
