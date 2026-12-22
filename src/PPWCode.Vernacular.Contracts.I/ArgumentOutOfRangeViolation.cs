// Copyright 2024 by PeopleWare n.v.
// Licensed under the Apache License, Version 2.0 (the "License");
// you may not use this file except in compliance with the License.
// You may obtain a copy of the License at
// http://www.apache.org/licenses/LICENSE-2.0
// Unless required by applicable law or agreed to in writing, software
// distributed under the License is distributed on an "AS IS" BASIS,
// WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either express or implied.
// See the License for the specific language governing permissions and
// limitations under the License.

using System;
using System.Runtime.CompilerServices;
using System.Runtime.Serialization;

namespace PPWCode.Vernacular.Contracts.I;

[Serializable]
public class ArgumentOutOfRangeViolation : PreConditionViolation
{
    private const string ParameterNameKey = nameof(ParameterNameKey);

    public ArgumentOutOfRangeViolation(
        string parameterName,
        string message,
        [CallerFilePath] string filePath = "",
        [CallerMemberName] string memberName = "",
        [CallerLineNumber] int lineNumber = 0)
        : base(
            message,
            filePath,
            memberName,
            lineNumber)
    {
        ParameterName = parameterName;
    }

#if !NETSTANDARD2_0 && !NET462_OR_GREATER
    [Obsolete(DiagnosticId = "SYSLIB0051")]
#endif
    protected ArgumentOutOfRangeViolation(SerializationInfo info, StreamingContext context)
        : base(info, context)
    {
    }

    public string? ParameterName
    {
        get => (string?)Data[ParameterNameKey];
        private set => Data[ParameterNameKey] = value;
    }
}
