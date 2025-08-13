using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

/// <summary>
/// Descripción breve de FriendlyException
/// </summary>
public class FriendlyException : Exception
{
    public FriendlyException(string message)
        : base(message) { }

}