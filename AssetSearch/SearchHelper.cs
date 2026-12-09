using DB.EF.Models;
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;

namespace AssetSearch
{
    internal class SearchHelper
    {
        public static string ResolveTitle<T>(T? model, bool isArabic, int id)

        {
            if (model is null) return $"#{id}";

            string primary = string.Empty;
            string secondary = string.Empty;

            switch (model)
            {
                case AssetClass _classModel:
                    primary = isArabic ? _classModel.TitleAR : _classModel.Title;
                    secondary = isArabic ? _classModel.Title : _classModel.TitleAR;
                    break;

                case Location _locatioModel:
                     primary = isArabic ? _locatioModel.TitleAR : _locatioModel.Title;
                    secondary = isArabic ? _locatioModel.Title : _locatioModel.TitleAR;
                    break;

                case Department _DepartmentModel:
                    primary = isArabic ? _DepartmentModel.TitleAR : _DepartmentModel.Title;
                    secondary = isArabic ? _DepartmentModel.Title : _DepartmentModel.TitleAR;
                    break;

                case AssetStatus _StateModel:
                    primary = isArabic ? _StateModel.TitleAR : _StateModel.Title;
                    secondary = isArabic ? _StateModel.Title : _StateModel.TitleAR;
                    break;

            }

            if (!string.IsNullOrWhiteSpace(primary)) return $"{id} {primary}";
            if (!string.IsNullOrWhiteSpace(secondary)) return $"{id} {secondary}";

            return $"#{id}";
        }
    }
}
