using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Courses.DataAccessLayer.Data.Enums
{
    public enum MessageType
    {
        Text = 1,
        Image,
        File,
        VideoLink,
        VoiceRecording,
        System,
        Edited // ADD THIS for edited messages
    }
}
