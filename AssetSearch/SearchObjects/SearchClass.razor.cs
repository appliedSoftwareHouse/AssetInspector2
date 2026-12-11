using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.JSInterop;
using Microsoft.EntityFrameworkCore;

namespace AssetSearch.SearchObjects
{
    public partial class SearchClass
    {
        private List<ListObject> Classes = [];
        private bool _loading = true;

        private int? _selectedId;
        private HashSet<int> _expandedIds = [];
        private ElementReference _keyContainer;
        private ElementReference _treeScrollContainer;

        private string DefaultImage; 

        #region On Initialized and After Rendered.
        protected override async Task OnInitializedAsync()
        {
            DefaultImage = GetDefaultImage();

            try
            {
                Classes = await dbContext.AssetClasses
                    .Select(ac => new ListObject
                    {
                        ID = ac.ID,
                        ParentID = ac.ParentID ?? 0,
                        Title = ac.Title,
                        ImagePath = DefaultImage
                    })
                    .ToListAsync();

                var firstRoot = Classes.FirstOrDefault(c => c.ParentID == 0);
                if (firstRoot != null)
                {
                    _selectedId = firstRoot.ID;
                    _expandedIds.Add(firstRoot.ID);
                }
            }
            catch (Exception ex)
            {
                dbContext.Error(ex, "SearchClass.razor", "OnInitializedAsync", "AssetSearch");
                Console.WriteLine($"SearchClass load error: {ex.Message}");
            }
            finally
            {
                _loading = false;
            }
        }

        private string GetDefaultImage()
        {
            var _BasePAth = Nav.BaseUri;
            var _ImagePath = Path.Combine(_BasePAth, "Images", "System", "NoPhoto.jpg");
            return _ImagePath;
        }

        protected override async Task OnAfterRenderAsync(bool firstRender)
        {
            if (firstRender)
                await FocusKeyContainer();
        }
        #endregion

        #region Nodes setup
        private IEnumerable<ListObject> Roots => Classes.Where(c => c.ParentID == 0).OrderBy(c => c.Title);
        private IEnumerable<ListObject> ChildrenOf(int id) => Classes.Where(c => c.ParentID == id).OrderBy(c => c.Title);
        private List<ListObject> SelectedChildren => _selectedId.HasValue ? [..ChildrenOf(_selectedId.Value)] : [];
        private ListObject? SelectedNode => _selectedId.HasValue ? Classes.FirstOrDefault(c => c.ID == _selectedId.Value) : null;
        #endregion

        #region Tree navigation

        private async Task ExpandSelected()
        {
            if (SelectedNode == null) return;
            if (!ChildrenOf(SelectedNode.ID).Any()) return;

            _expandedIds.Add(SelectedNode.ID);

            StateHasChanged();
            await FocusKeyContainer();
        }

        private bool CanExpandSelected()
        {
            return SelectedNode != null && ChildrenOf(SelectedNode.ID).Any();
        }

        private async Task MoveNext()
        {
            var order = FlattenVisibleTree().ToList();
            if (order.Count == 0) return;

            var idx = _selectedId.HasValue
                ? order.FindIndex(n => n.ID == _selectedId.Value)
                : -1;

            if (idx < order.Count - 1)
            {
                _selectedId = order[idx + 1].ID;
                StateHasChanged();
                await ScrollSelectedIntoView();
            }
            await FocusKeyContainer();
        }

        private async Task MovePrev()
        {
            var order = FlattenVisibleTree().ToList();
            if (order.Count == 0) return;

            var idx = _selectedId.HasValue
                ? order.FindIndex(n => n.ID == _selectedId.Value)
                : -1;

            if (idx > 0)
            {
                _selectedId = order[idx - 1].ID;
                StateHasChanged();
                await ScrollSelectedIntoView();
            }
            await FocusKeyContainer();
        }

        private IEnumerable<ListObject> FlattenVisibleTree()
        {
            foreach (var root in Roots)
            {
                yield return root;
                if (_expandedIds.Contains(root.ID))
                {
                    foreach (var n in FlattenDescendants(root.ID))
                        yield return n;
                }
            }
        }

        private IEnumerable<ListObject> FlattenDescendants(int parentId)
        {
            foreach (var child in ChildrenOf(parentId))
            {
                yield return child;
                if (_expandedIds.Contains(child.ID))
                {
                    foreach (var d in FlattenDescendants(child.ID))
                        yield return d;
                }
            }
        }

        private async Task ToggleExpand(int id)
        {
            if (!_expandedIds.Remove(id))
                _expandedIds.Add(id);

            StateHasChanged();
            await FocusKeyContainer();
        }

        private async Task SelectNode(ListObject node)
        {
            _selectedId = node.ID;
            _expandedIds.Add(node.ID);

            StateHasChanged();
            await ScrollSelectedIntoView();
            await FocusKeyContainer();
        }

        private async Task DrillInto(ListObject node)
        {
            if (!ChildrenOf(node.ID).Any())
            {
                await FocusKeyContainer();
                return;
            }

            _selectedId = node.ID;
            _expandedIds.Add(node.ID);

            StateHasChanged();
            await ScrollSelectedIntoView();
            await FocusKeyContainer();
        }

        private async Task GoUp()
        {
            if (SelectedNode == null) return;

            if (SelectedNode.ParentID > 0)
            {
                _selectedId = SelectedNode.ParentID;
                _expandedIds.Add(SelectedNode.ParentID);
                StateHasChanged();
                await ScrollSelectedIntoView();
            }

            await FocusKeyContainer();
        }

        private async Task DrillSelected()
        {
            if (SelectedNode == null) return;

            var firstChild = ChildrenOf(SelectedNode.ID).FirstOrDefault();
            if (firstChild == null)
            {
                await FocusKeyContainer();
                return;
            }

            _expandedIds.Add(SelectedNode.ID);
            _selectedId = firstChild.ID;

            StateHasChanged();
            await ScrollSelectedIntoView();
            await FocusKeyContainer();
        }
        #endregion

        #region Can Move
        private bool CanMovePrev()
        {
            var order = FlattenVisibleTree().ToList();
            if (order.Count == 0) return false;
            var idx = _selectedId.HasValue ? order.FindIndex(n => n.ID == _selectedId.Value) : -1;
            return idx > 0;
        }

        private bool CanMoveNext()
        {
            var order = FlattenVisibleTree().ToList();
            if (order.Count == 0) return false;
            var idx = _selectedId.HasValue ? order.FindIndex(n => n.ID == _selectedId.Value) : -1;
            return idx >= 0 && idx < order.Count - 1;
        }
        #endregion

        #region Selection / Close
        private async Task SelectChild(ListObject child)
        {
            _selectedId = child.ID;
            StateHasChanged();
            await Task.Delay(400);
            await OnClosed.InvokeAsync(child.ID);
        }

        private async Task Confirm()
        {
            await OnClosed.InvokeAsync(_selectedId);
        }

        private async Task Cancel()
        {
            await OnClosed.InvokeAsync(null);
        }
        #endregion

        #region Collapse / Expand All
        private void CollapseAll()
        {
            _expandedIds.Clear();
        }

        private void ExpandAll()
        {
            _expandedIds = Classes
                .Where(c => Classes.Any(x => x.ParentID == c.ID))
                .Select(c => c.ID)
                .ToHashSet();
        }
        #endregion

        #region Keyboard
        private async Task HandleKeyDown(KeyboardEventArgs e)
        {
            switch (e.Key)
            {
                case "ArrowLeft":
                    await GoUp();
                    break;
                case "ArrowRight":
                    await DrillSelected();
                    break;
                case "ArrowUp":
                    await MovePrev();
                    break;
                case "ArrowDown":
                    await MoveNext();
                    break;
            }
        }

        private async Task FocusKeyContainer()
        {
            try
            {
                await _keyContainer.FocusAsync();
            }
            catch { }
        }
        #endregion

        #region Scroll (self-contained, no external JS file needed)
        private async Task ScrollSelectedIntoView()
        {
            if (!_selectedId.HasValue) return;

            try
            {
                // Yield to let Blazor flush the DOM update before scrolling
                await Task.Yield();

                await JS.InvokeVoidAsync("eval", $@"
                (function() {{
                    var el = document.getElementById('tree-node-{_selectedId.Value}');
                    if (!el) return;
                    var parent = el.parentElement;
                    while (parent && parent !== document.body) {{
                        var style = getComputedStyle(parent);
                        if ((style.overflowY === 'auto' || style.overflowY === 'scroll')
                            && parent.scrollHeight > parent.clientHeight) {{
                            break;
                        }}
                        parent = parent.parentElement;
                    }}
                    if (!parent || parent === document.body) {{
                        el.scrollIntoView({{ block: 'nearest' }});
                        return;
                    }}
                    var elRect = el.getBoundingClientRect();
                    var parentRect = parent.getBoundingClientRect();
                    var elTop = elRect.top - parentRect.top + parent.scrollTop;
                    var elBottom = elTop + el.offsetHeight;
                    if (elTop < parent.scrollTop) {{
                        parent.scrollTop = elTop;
                    }} else if (elBottom > parent.scrollTop + parent.clientHeight) {{
                        parent.scrollTop = elBottom - parent.clientHeight;
                    }}
                }})();
            ");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Scroll error: {ex.Message}");
            }
        }
        #endregion

        public class ListObject
        {
            public int ID { get; set; }
            public int ParentID { get; set; }
            public string Title { get; set; } = string.Empty;
            public string ImagePath { get; set; }
        }
    }
}
