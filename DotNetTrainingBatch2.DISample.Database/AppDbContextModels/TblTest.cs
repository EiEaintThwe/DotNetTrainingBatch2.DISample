using System;
using System.Collections.Generic;

namespace DotNetTrainingBatch2.DISample.Database.AppDbContextModels;

public partial class TblTest
{
    public int TestId { get; set; }

    public int TestCode { get; set; }

    public string TestName { get; set; } = null!;
}
