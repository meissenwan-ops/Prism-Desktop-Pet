#!/usr/bin/python3
"""Prism desktop window for GTK 3 and WebKitGTK 4.1."""
from pathlib import Path
import os
import sys
if os.environ.get('DISPLAY'):
    os.environ.setdefault('GDK_BACKEND','x11')
try:
    import gi
    gi.require_version('Gtk','3.0')
    gi.require_version('Gdk','3.0')
    gi.require_version('WebKit2','4.1')
    from gi.repository import Gtk,Gdk,GLib,WebKit2
except (ImportError,ValueError) as error:
    print(error, file=sys.stderr)
    sys.exit('Prism requires GTK 3, PyGObject and WebKitGTK 4.1. See README.txt.\nPrism 需要 GTK 3、PyGObject 和 WebKitGTK 4.1，请参阅同目录的使用说明。')
GLib.set_prgname('prism-desktop-pet')
GLib.set_application_name('Prism')
root=Path(__file__).resolve().parent
class Pet:
    def __init__(self):
        self.size=172
        self.active=False
        self.top=True
        self.flags=set()
        self.ignore=False
        w=self.window=Gtk.Window(title='Prism')
        w.set_decorated(False)
        w.set_keep_above(True)
        w.set_app_paintable(True)
        w.set_default_size(520,600)
        w.set_position(Gtk.WindowPosition.CENTER)
        visual=w.get_screen().get_rgba_visual()
        if visual:w.set_visual(visual)
        w.connect('destroy',lambda *_:Gtk.main_quit())
        w.set_icon_from_file(str(root/'icon.png'))
        m=WebKit2.UserContentManager()
        m.connect('script-message-received::prism',self.message)
        m.register_script_message_handler('prism')
        self.view=v=WebKit2.WebView.new_with_user_content_manager(m)
        v.get_settings().set_enable_html5_local_storage(True)
        v.set_background_color(Gdk.RGBA(0,0,0,0))
        v.connect('context-menu',lambda *_: True)
        v.connect('create',lambda *_:None)
        v.load_uri((root/'index.html').as_uri())
        w.add(v)
        w.show_all()
        GLib.timeout_add(33,self.tick)
    def workarea(self):
        display=self.window.get_display()
        monitor=display.get_monitor_at_window(self.window.get_window())
        return monitor.get_workarea()
    def message(self,manager,result):
        terms=result.get_js_value().to_string().split()
        if not terms:return
        command=terms[0]
        try:args=[int(x) for x in terms[1:]]
        except ValueError:return
        w=self.window
        r=self.workarea()
        if command=='quit':w.destroy()
        elif command=='top':
            self.top=not self.top
            w.set_keep_above(self.top)
        elif command in ('ready','size') and len(args)==1:
            self.size=min(232,max(120,args[0]))
            if not self.active:
                self.active=True
                w.resize(304,310)
                w.move(r.x+r.width-304,r.y+r.height-320)
            else:
                x,y=w.get_position()
                w.move(max(r.x,min(x,r.x+r.width-304)),max(r.y,min(y,r.y+r.height-310)))
        elif command in ('menu','hold','speech'):
            if args==[1]:self.flags.add(command)
            else:self.flags.discard(command)
        elif command=='move' and self.active and len(args)==2:
            x,y=args
            w.move(r.x+min(r.width-152-self.size//2,max(self.size//2-152,x)),
                   r.y+min(r.height-310,max(self.size-306,y)))
    def tick(self):
        if not self.active:return True
        w=self.window
        r=self.workarea()
        x,y=w.get_position()
        pointer=w.get_display().get_default_seat().get_pointer()
        _,px,py=pointer.get_position()
        a,b=px-x,py-y
        skip=(abs(a-152)>.49*self.size or b<306-self.size*1.04) and not self.flags
        if skip!=self.ignore:
            w.get_window().set_pass_through(skip)
            self.ignore=skip
        data=(a,b,x-r.x,y-r.y,r.width,r.height)
        js='window.prismPointer&&window.prismPointer(%d,%d,%d,%d,%d,%d)'%data
        self.view.run_javascript(js,None,None,None)
        return True
if __name__=='__main__':
    pet=Pet()
    Gtk.main()
