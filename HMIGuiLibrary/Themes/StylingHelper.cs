using System.Windows;
using System.Windows.Media;

namespace HMIGuiLibrary.Themes {
    public static class StylingHelper {
        public static Style GetStyle(string style_name, string local_resource_dictionary_filename = "Generic.xaml") {
            return GetStyle(style_name, new Uri("/HMIGuiLibrary;component/Themes/" + local_resource_dictionary_filename, UriKind.RelativeOrAbsolute));
        }

        public static Style GetStyle(string style_name, Uri resource_dictionary_uri) {
            ResourceDictionary rd = new ResourceDictionary { Source = resource_dictionary_uri };

            if (rd[style_name] is Style s) {
                return s;
            } else {
                throw new KeyNotFoundException("Did not find style " + style_name + " in " + resource_dictionary_uri.ToString());
            }
        }

        public static Brush GetBrush(string brush_name, string local_resource_dictionary_filename = "Generic.xaml") {
            return GetBrush(brush_name, new Uri("/HMIGuiLibrary;component/Themes/" + local_resource_dictionary_filename, UriKind.RelativeOrAbsolute));
        }

        public static Brush GetBrush(string brush_name, Uri resource_dictionary_uri) {
            ResourceDictionary rd = new ResourceDictionary { Source = resource_dictionary_uri };

            if (rd[brush_name] is Brush b) {
                return b;
            } else {
                throw new KeyNotFoundException("Did not find brush " + brush_name + " in " + resource_dictionary_uri.ToString());
            }
        }
    }
}
