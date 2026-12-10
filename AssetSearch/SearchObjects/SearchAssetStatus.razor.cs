using Microsoft.AspNetCore.Components;
using System.Globalization;

namespace AssetSearch.SearchObjects
{
    public partial class SearchAssetStatus
    {
        public record StatusModel(int Id, string Name);
        private bool IsArabic => CultureInfo.CurrentUICulture.TwoLetterISOLanguageName == "ar";
        private bool _loading = true;
        private List<StatusModel> _left = [];
        private List<StatusModel> _right = [];
        private HashSet<int> _leftSelected = [];
        private HashSet<int> _rightSelected = [];

        protected override void OnInitialized()
        {
            var all = dbContext.AssetStatuses
                .ToList()
                .Select(e => new StatusModel(
                    e.ID,
                    SearchHelper.ResolveTitle(e, IsArabic, e.ID)))
                .OrderBy(s => s.Id)
                .ToList();

            // Preload from the caller's selection, if any
            if (SelectedIds is { Count: > 0 })
            {
                _right = [.. all.Where(s => SelectedIds.Contains(s.Id))];
                _left = [..all.Where(s => !SelectedIds.Contains(s.Id))];
            }
            else
            {
                _left = all;
            }

            _loading = false;
        }

        private void OnLeftSelectionChanged(ChangeEventArgs e) => _leftSelected = ParseSelected(e);
        private void OnRightSelectionChanged(ChangeEventArgs e) => _rightSelected = ParseSelected(e);

        private static HashSet<int> ParseSelected(ChangeEventArgs e)
        {
            var arr = e.Value as string[];
            return arr?.Select(int.Parse).ToHashSet() ?? [];
        }

        private void Add()
        {
            var moved = _left.Where(s => _leftSelected.Contains(s.Id)).ToList();
            _left = [.._left.Except(moved)];
            _right = [.._right.Concat(moved).OrderBy(s => s.Id)];
            _leftSelected.Clear();
        }

        private void AddAll()
        {
            _right = [.._right.Concat(_left).OrderBy(s => s.Id)];
            _left.Clear();
            _leftSelected.Clear();
        }

        private void Remove()
        {
            var moved = _right.Where(s => _rightSelected.Contains(s.Id)).ToList();
            _right = [.._right.Except(moved)];
            _left = [.._left.Concat(moved).OrderBy(s => s.Id)];
            _rightSelected.Clear();
        }

        private void RemoveAll()
        {
            _left = [.. _left.Concat(_right).OrderBy(s => s.Id)];
            _right.Clear();
            _rightSelected.Clear();
        }

        private void AddOne(StatusModel s)
        {
            _left.Remove(s);
            if (!_right.Contains(s))
                _right = [.. _right.Append(s).OrderBy(x => x.Id)];
        }

        private void RemoveOne(StatusModel s)
        {
            _right.Remove(s);
            if (!_left.Contains(s))
                _left = [.. _left.Append(s).OrderBy(x => x.Id)];
        }

        private Task Confirm() => OnClosed.InvokeAsync([.. _right.Select(x => x.Id)]);
        private Task Cancel() => OnClosed.InvokeAsync(new HashSet<int>());
    }
}
